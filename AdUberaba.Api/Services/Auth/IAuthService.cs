using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.Auth;

public interface IAuthService
{
    Task<LoginResponse?> LoginAsync(LoginRequest request, CancellationToken cancellationToken);

    Task RequestFirstAccessAsync(FirstAccessRequest request, CancellationToken cancellationToken);

    Task<UserProfileDto?> CreateMinisterAsync(
        CreateMinisterRequest request,
        CancellationToken cancellationToken);

    Task<LoginResponse?> ChangePasswordAsync(
        int userId,
        ChangePasswordRequest request,
        CancellationToken cancellationToken);

    Task<UserProfileDto?> GetProfileAsync(int userId, CancellationToken cancellationToken);

    Task<UserProfileDto?> UpdateProfileAsync(
        int userId,
        UpdateProfileRequest request,
        CancellationToken cancellationToken);
}
