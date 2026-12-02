using AdUberaba.Api.Models;

namespace Aduberaba.Data.Interfaces;

public interface IMemberRepository
{
    Task<IReadOnlyList<Member>> GetAllAsync(
        int? congregationId,
        CancellationToken cancellationToken);

    Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<bool> CongregationExistsAsync(int congregationId, CancellationToken cancellationToken);
    Task<bool> CpfExistsAsync(string cpf, int? exceptMemberId, CancellationToken cancellationToken);
    Task AddAsync(Member member, CancellationToken cancellationToken);
    void Remove(Member member);
    Task SaveChangesAsync(CancellationToken cancellationToken);
}
