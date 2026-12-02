using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using Aduberaba.Data.Interfaces;

namespace AdUberaba.Api.Services.Members;

public sealed class MemberService : IMemberService
{
    private readonly IMemberRepository _members;

    public MemberService(IMemberRepository members)
    {
        _members = members;
    }

    public async Task<IReadOnlyList<MemberDto>> GetAllAsync(
        int? congregationId,
        CancellationToken cancellationToken)
    {
        var members = await _members.GetAllAsync(congregationId, cancellationToken);
        return members.Select(ToDto).ToList();
    }

    public async Task<MemberDto?> GetByIdAsync(int id, CancellationToken cancellationToken)
    {
        var member = await _members.GetByIdAsync(id, cancellationToken);
        return member is null ? null : ToDto(member);
    }

    public async Task<MemberDto> CreateAsync(
        MemberRequest request,
        CancellationToken cancellationToken)
    {
        if (!await _members.CongregationExistsAsync(request.CongregationId, cancellationToken))
            throw new ResourceNotFoundException("A congregação informada não foi encontrada.");

        var cpf = NormalizeCpf(request.Cpf);
        if (await _members.CpfExistsAsync(cpf, null, cancellationToken))
            throw new ResourceConflictException("Já existe um membro cadastrado com este CPF.");

        var member = new Member
        {
            FirstName = request.FirstName.Trim(),
            LastName = request.LastName.Trim(),
            Phone = request.Phone.Trim(),
            Email = TrimOrNull(request.Email),
            Cpf = cpf,
            DocumentId = request.DocumentId.Trim(),
            Cep = request.Cep.Trim(),
            Address = request.Address.Trim(),
            City = request.City.Trim(),
            State = request.State.Trim().ToUpperInvariant(),
            CongregationId = request.CongregationId,
            IsActive = request.Status,
            CreatedAt = DateTime.UtcNow
        };

        await _members.AddAsync(member, cancellationToken);
        await _members.SaveChangesAsync(cancellationToken);

        var createdMember = await _members.GetByIdAsync(member.Id, cancellationToken);
        return createdMember is null
            ? throw new InvalidOperationException("O membro criado não foi encontrado.")
            : ToDto(createdMember);
    }

    public async Task<MemberDto?> UpdateAsync(
        int id,
        MemberRequest request,
        CancellationToken cancellationToken)
    {
        var member = await _members.GetByIdAsync(id, cancellationToken);
        if (member is null)
            return null;

        if (!await _members.CongregationExistsAsync(request.CongregationId, cancellationToken))
            throw new ResourceNotFoundException("A congregação informada não foi encontrada.");

        var cpf = NormalizeCpf(request.Cpf);
        if (await _members.CpfExistsAsync(cpf, id, cancellationToken))
            throw new ResourceConflictException("Já existe um membro cadastrado com este CPF.");

        member.FirstName = request.FirstName.Trim();
        member.LastName = request.LastName.Trim();
        member.Phone = request.Phone.Trim();
        member.Email = TrimOrNull(request.Email);
        member.Cpf = cpf;
        member.DocumentId = request.DocumentId.Trim();
        member.Cep = request.Cep.Trim();
        member.Address = request.Address.Trim();
        member.City = request.City.Trim();
        member.State = request.State.Trim().ToUpperInvariant();
        member.CongregationId = request.CongregationId;
        member.IsActive = request.Status;
        member.UpdatedAt = DateTime.UtcNow;

        await _members.SaveChangesAsync(cancellationToken);
        return ToDto(member);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var member = await _members.GetByIdAsync(id, cancellationToken);
        if (member is null)
            return false;

        _members.Remove(member);
        await _members.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string NormalizeCpf(string cpf) =>
        new(cpf.Where(char.IsDigit).ToArray());

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static MemberDto ToDto(Member member) =>
        new(
            member.Id,
            member.FirstName,
            member.LastName,
            member.Phone,
            member.Email,
            member.Cpf,
            member.DocumentId,
            member.Cep,
            member.Address,
            member.City,
            member.State,
            member.CongregationId,
            member.IsActive,
            member.CreatedAt,
            member.Congregation?.Name);
}
