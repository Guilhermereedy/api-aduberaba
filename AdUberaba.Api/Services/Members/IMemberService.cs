using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.Members;

public interface IMemberService
{
    Task<IReadOnlyList<MemberDto>> GetAllAsync(
        int? congregationId,
        CancellationToken cancellationToken);

    Task<MemberDto?> GetByIdAsync(int id, CancellationToken cancellationToken);
    Task<MemberDto> CreateAsync(MemberRequest request, CancellationToken cancellationToken);
    Task<MemberDto?> UpdateAsync(int id, MemberRequest request, CancellationToken cancellationToken);
    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
