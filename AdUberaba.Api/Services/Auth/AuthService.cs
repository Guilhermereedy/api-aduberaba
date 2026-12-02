using System.IdentityModel.Tokens.Jwt;
using System.Security.Cryptography;
using System.Security.Claims;
using System.Text;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services.Email;
using AdUberaba.Api.Settings;
using Aduberaba.Data.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace AdUberaba.Api.Services.Auth;

public sealed class AuthService : IAuthService
{
    private readonly IUsers _users;
    private readonly JwtOptions _options;
    private readonly IEmailSender _emailSender;

    public AuthService(
        IUsers users,
        IOptions<JwtOptions> options,
        IEmailSender emailSender)
    {
        _users = users;
        _options = options.Value;
        _emailSender = emailSender;
    }

    public async Task<LoginResponse?> LoginAsync(
        LoginRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByCredentialAsync(request.Username, cancellationToken);
        if (user is null ||
            !user.IsActive ||
            IsTemporaryPasswordExpired(user) ||
            !BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
        {
            return null;
        }

        return CreateLoginResponse(user);
    }

    public async Task RequestFirstAccessAsync(
        FirstAccessRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByEmailAsync(request.Email, cancellationToken);
        if (user is null ||
            !user.IsActive ||
            !string.Equals(user.Role, "minister", StringComparison.OrdinalIgnoreCase))
        {
            return;
        }

        var temporaryPassword = GenerateTemporaryPassword();
        var previousPasswordHash = user.PasswordHash;
        var previousMustChangePassword = user.MustChangePassword;
        var previousExpiration = user.TemporaryPasswordExpiresAt;

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(temporaryPassword);
        user.MustChangePassword = true;
        user.TemporaryPasswordExpiresAt = DateTime.UtcNow.AddHours(24);
        _users.Update(user);
        await _users.SaveChangesAsync(cancellationToken);

        try
        {
            await _emailSender.SendTemporaryPasswordAsync(
                user.Email,
                temporaryPassword,
                cancellationToken);
        }
        catch
        {
            user.PasswordHash = previousPasswordHash;
            user.MustChangePassword = previousMustChangePassword;
            user.TemporaryPasswordExpiresAt = previousExpiration;
            _users.Update(user);
            await _users.SaveChangesAsync(cancellationToken);
            throw;
        }
    }

    public async Task<UserProfileDto?> CreateMinisterAsync(
        CreateMinisterRequest request,
        CancellationToken cancellationToken)
    {
        var username = request.Username.Trim();
        var email = request.Email.Trim();
        if (await _users.GetByCredentialAsync(username, cancellationToken) is not null ||
            await _users.GetByEmailAsync(email, cancellationToken) is not null)
        {
            return null;
        }

        var temporaryPassword = GenerateTemporaryPassword();
        var user = new Aduberaba.Data.Entities.User
        {
            Username = username,
            Email = email,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(temporaryPassword),
            Role = "minister",
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim(),
            Cargo = string.IsNullOrWhiteSpace(request.Cargo) ? null : request.Cargo.Trim(),
            IsActive = true,
            MustChangePassword = true,
            TemporaryPasswordExpiresAt = DateTime.UtcNow.AddHours(24)
        };

        await _users.AddAsync(user, cancellationToken);
        await _users.SaveChangesAsync(cancellationToken);

        try
        {
            await _emailSender.SendTemporaryPasswordAsync(
                user.Email,
                temporaryPassword,
                cancellationToken);
        }
        catch (Exception sendException)
        {
            _users.Delete(user);
            try
            {
                await _users.SaveChangesAsync(cancellationToken);
            }
            catch (Exception rollbackException)
            {
                throw new AggregateException(
                    "O envio do acesso inicial falhou e não foi possível remover a conta criada.",
                    sendException,
                    rollbackException);
            }

            throw;
        }

        return ToProfileDto(user);
    }

    public async Task<LoginResponse?> ChangePasswordAsync(
        int userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null ||
            !user.IsActive ||
            !BCrypt.Net.BCrypt.Verify(request.CurrentPassword, user.PasswordHash) ||
            IsTemporaryPasswordExpired(user))
        {
            return null;
        }

        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.NewPassword);
        user.MustChangePassword = false;
        user.TemporaryPasswordExpiresAt = null;
        _users.Update(user);
        await _users.SaveChangesAsync(cancellationToken);

        return CreateLoginResponse(user);
    }

    public async Task<UserProfileDto?> GetProfileAsync(
        int userId,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        return user is null || !user.IsActive ? null : ToProfileDto(user);
    }

    public async Task<UserProfileDto?> UpdateProfileAsync(
        int userId,
        UpdateProfileRequest request,
        CancellationToken cancellationToken)
    {
        var user = await _users.GetByIdAsync(userId, cancellationToken);
        if (user is null || !user.IsActive)
        {
            return null;
        }

        user.FirstName = request.FirstName.Trim();
        user.LastName = request.LastName.Trim();
        user.Phone = string.IsNullOrWhiteSpace(request.Phone) ? null : request.Phone.Trim();
        user.Cargo = string.IsNullOrWhiteSpace(request.Cargo) ? null : request.Cargo.Trim();
        user.UpdatedAt = DateTime.UtcNow;
        _users.Update(user);
        await _users.SaveChangesAsync(cancellationToken);

        return ToProfileDto(user);
    }

    private LoginResponse CreateLoginResponse(Aduberaba.Data.Entities.User user)
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new Claim(ClaimTypes.Name, user.Username),
            new Claim(ClaimTypes.Email, user.Email),
            new Claim(ClaimTypes.Role, user.Role),
            new Claim("must_change_password", user.MustChangePassword.ToString())
        };
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_options.Key));
        var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expires = DateTime.UtcNow.AddHours(_options.ExpirationHours);
        var token = new JwtSecurityToken(
            _options.Issuer,
            _options.Audience,
            claims,
            expires: expires,
            signingCredentials: credentials);
        var tokenValue = new JwtSecurityTokenHandler().WriteToken(token);

        return new LoginResponse(
            tokenValue,
            new AuthUserDto(
                user.Id,
                user.Username,
                user.Email,
                user.Role,
                user.CongregationId,
                user.MustChangePassword));
    }

    private static UserProfileDto ToProfileDto(Aduberaba.Data.Entities.User user) =>
        new(
            user.Id,
            user.Username,
            user.Email,
            user.FirstName,
            user.LastName,
            user.Phone,
            user.Cargo);

    private static string GenerateTemporaryPassword()
    {
        const string characters = "ABCDEFGHJKLMNPQRSTUVWXYZabcdefghijkmnopqrstuvwxyz23456789!@#$%";
        return new string(Enumerable.Range(0, 20)
            .Select(_ => characters[RandomNumberGenerator.GetInt32(characters.Length)])
            .ToArray());
    }

    private static bool IsTemporaryPasswordExpired(Aduberaba.Data.Entities.User user) =>
        user.MustChangePassword &&
        (!user.TemporaryPasswordExpiresAt.HasValue ||
         user.TemporaryPasswordExpiresAt.Value <= DateTime.UtcNow);
}
