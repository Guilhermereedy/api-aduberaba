using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.Congregations;

public interface ICongregationService
{
    Task<IReadOnlyList<CongregationDto>> GetAllAsync(CancellationToken cancellationToken);
    Task<CongregationDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<CongregationDto> CreateAsync(CongregationRequest request, CancellationToken cancellationToken);
    Task<CongregationDto?> UpdateAsync(int id, CongregationRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
