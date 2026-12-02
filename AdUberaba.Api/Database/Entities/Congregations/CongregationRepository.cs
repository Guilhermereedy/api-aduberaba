using AdUberaba.Api.Data;
using AdUberaba.Api.Models;
using Aduberaba.Data.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Aduberaba.Data.Repositories;

public sealed class CongregationRepository : ICongregationRepository
{
    private readonly AdUberabaContext _context;

    public CongregationRepository(AdUberabaContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<Congregation>> GetAllAsync(CancellationToken cancellationToken) =>
        await _context.Congregations
            .AsNoTracking()
            .OrderBy(congregation => congregation.Name)
            .Select(congregation => new Congregation
            {
                Id = congregation.Id,
                Name = congregation.Name,
                Address = congregation.Address,
                Neighborhood = congregation.Neighborhood,
                City = congregation.City,
                State = congregation.State,
                Cep = congregation.Cep,
                Latitude = congregation.Latitude,
                Longitude = congregation.Longitude,
                Phone = congregation.Phone,
                Responsible = congregation.Responsible,
                ServiceTime = congregation.ServiceTime,
                YoutubeChannel = congregation.YoutubeChannel,
                InstagramAccount = congregation.InstagramAccount,
                IsActive = congregation.IsActive,
                CreatedAt = congregation.CreatedAt,
                UpdatedAt = congregation.UpdatedAt,
                MemberCount = congregation.Members.Count
            })
            .ToListAsync(cancellationToken);

    public Task<Congregation?> GetByIdAsync(int id, CancellationToken cancellationToken) =>
        _context.Congregations
            .AsNoTracking()
            .Where(congregation => congregation.Id == id)
            .Select(congregation => new Congregation
            {
                Id = congregation.Id,
                Name = congregation.Name,
                Address = congregation.Address,
                Neighborhood = congregation.Neighborhood,
                City = congregation.City,
                State = congregation.State,
                Cep = congregation.Cep,
                Latitude = congregation.Latitude,
                Longitude = congregation.Longitude,
                Phone = congregation.Phone,
                Responsible = congregation.Responsible,
                ServiceTime = congregation.ServiceTime,
                YoutubeChannel = congregation.YoutubeChannel,
                InstagramAccount = congregation.InstagramAccount,
                IsActive = congregation.IsActive,
                CreatedAt = congregation.CreatedAt,
                UpdatedAt = congregation.UpdatedAt,
                MemberCount = congregation.Members.Count
            })
            .FirstOrDefaultAsync(cancellationToken);

    public Task<Congregation?> GetTrackedByIdAsync(int id, CancellationToken cancellationToken) =>
        _context.Congregations.FirstOrDefaultAsync(
            congregation => congregation.Id == id,
            cancellationToken);

    public Task<bool> NameExistsAsync(
        string name,
        int? exceptCongregationId,
        CancellationToken cancellationToken)
    {
        var query = _context.Congregations.Where(congregation => congregation.Name == name);
        if (exceptCongregationId.HasValue)
            query = query.Where(congregation => congregation.Id != exceptCongregationId.Value);

        return query.AnyAsync(cancellationToken);
    }

    public Task<bool> HasMembersAsync(int id, CancellationToken cancellationToken) =>
        _context.Members.AnyAsync(member => member.CongregationId == id, cancellationToken);

    public Task AddAsync(Congregation congregation, CancellationToken cancellationToken) =>
        _context.Congregations.AddAsync(congregation, cancellationToken).AsTask();

    public void Remove(Congregation congregation) => _context.Congregations.Remove(congregation);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        _context.SaveChangesAsync(cancellationToken);
}
