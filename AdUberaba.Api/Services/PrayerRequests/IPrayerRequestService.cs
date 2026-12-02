using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.PrayerRequests;

public interface IPrayerRequestService
{
    Task<IReadOnlyList<PrayerRequestDto>> GetAllAsync(CancellationToken cancellationToken);

    Task CreateAsync(CreatePrayerRequest request, CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
