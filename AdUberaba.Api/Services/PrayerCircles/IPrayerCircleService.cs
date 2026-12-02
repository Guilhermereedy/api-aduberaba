using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.PrayerCircles;

public interface IPrayerCircleService
{
    Task<IReadOnlyList<PrayerCircleDto>> GetAllAsync(CancellationToken cancellationToken);

    Task<PrayerCircleDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<PrayerCircleDto> CreateAsync(
        PrayerCircleRequest request,
        CancellationToken cancellationToken);

    Task<PrayerCircleDto?> UpdateAsync(
        int id,
        PrayerCircleRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
