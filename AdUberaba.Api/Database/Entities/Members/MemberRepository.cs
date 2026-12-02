using AdUberaba.Api.Data;
using AdUberaba.Api.Models;
using Aduberaba.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aduberaba.Data.Repositories;

public sealed class MemberRepository : IMemberRepository
{
    private readonly AdUberabaContext _context;

    public MemberRepository(AdUberabaContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Member>> GetAllAsync(
        int? congregationId,
        CancellationToken cancellationToken)
    {
        var query = _context.Members
            .AsNoTracking()
            .Include(member => member.Congregation)
            .AsQueryable();

        if (congregationId.HasValue)
            query = query.Where(member => member.CongregationId == congregationId.Value);

        return await query
            .OrderBy(member => member.LastName)
            .ThenBy(member => member.FirstName)
            .ToListAsync(cancellationToken);
    }

    public Task<Member?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _context.Members
            .Include(member => member.Congregation)
            .FirstOrDefaultAsync(member => member.Id == id, cancellationToken);

    public Task<bool> CongregationExistsAsync(int congregationId, CancellationToken cancellationToken) =>
        _context.Congregations.AnyAsync(
            congregation => congregation.Id == congregationId,
            cancellationToken);

    public Task<bool> CpfExistsAsync(
        string cpf,
        int? exceptMemberId,
        CancellationToken cancellationToken)
    {
        var query = _context.Members.Where(member => member.Cpf == cpf);
        if (exceptMemberId.HasValue)
            query = query.Where(member => member.Id != exceptMemberId.Value);

        return query.AnyAsync(cancellationToken);
    }

    public Task AddAsync(Member member, CancellationToken cancellationToken) =>
        _context.Members.AddAsync(member, cancellationToken).AsTask();

    public void Remove(Member member) => _context.Members.Remove(member);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _context.SaveChangesAsync(cancellationToken);
}
