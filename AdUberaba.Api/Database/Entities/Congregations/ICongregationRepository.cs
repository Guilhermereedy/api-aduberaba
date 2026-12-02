using AdUberaba.Api.Models;

namespace Aduberaba.Data.Interfaces;

public interface ICongregationRepository
{
    Task<IReadOnlyList<Congregation>> GetAllAsync(CancellationToken cancellationToken);
    Task<Congregation?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<Congregation?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> NameExistsAsync(string name, int? exceptCongregationId, CancellationToken cancellationToken);
    Task<bool> HasMembersAsync(int id, CancellationToken cancellationToken);
    Task AddAsync(Congregation congregation, CancellationToken cancellationToken);
    void Remove(Congregation congregation);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
