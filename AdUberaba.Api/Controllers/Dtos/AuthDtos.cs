using System.ComponentModel.DataAnnotations;

namespace AdUberaba.Api.Dtos;

public sealed class LoginRequest
{
    [Required, StringLength(256)]
    public string Username { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Password { get; set; } = string.Empty;
}

public sealed class FirstAccessRequest
{
    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;
}

public sealed class CreateMinisterRequest
{
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string LastName { get; set; } = string.Empty;

    [Phone, StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(100)]
    public string? Cargo { get; set; }
}

public sealed class BootstrapAdminRequest
{
    [Required, StringLength(50)]
    public string Username { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(256)]
    public string Email { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string LastName { get; set; } = string.Empty;

    [Required, MinLength(12), StringLength(200)]
    public string Password { get; set; } = string.Empty;
}

public sealed class ChangePasswordRequest
{
    [Required, StringLength(200)]
    public string CurrentPassword { get; set; } = string.Empty;

    [Required, MinLength(12), StringLength(200)]
    public string NewPassword { get; set; } = string.Empty;
}

public sealed class UpdateProfileRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string LastName { get; set; } = string.Empty;

    [Phone, StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(100)]
    public string? Cargo { get; set; }
}

public sealed record AuthUserDto(
    int Id,
    string Username,
    string Email,
    string Role,
    int? CongregationId,
    bool MustChangePassword);

public sealed record LoginResponse(string Token, AuthUserDto User);

public sealed record UserProfileDto(
    int Id,
    string Username,
    string Email,
    string FirstName,
    string LastName,
    string? Phone,
    string? Cargo);
