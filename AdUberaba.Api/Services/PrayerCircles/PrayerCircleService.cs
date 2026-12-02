using AdUberaba.Api.Data;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AdUberaba.Api.Services.PrayerCircles;

public sealed class PrayerCircleService : IPrayerCircleService
{
    private readonly AdUberabaContext _context;

    public PrayerCircleService(AdUberabaContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PrayerCircleDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var circles = await _context.PrayerCircles
            .AsNoTracking()
            .OrderBy(circle => circle.Neighborhood)
            .ThenBy(circle => circle.Name)
            .ToListAsync(cancellationToken);

        return circles.Select(ToDto).ToList();
    }

    public async Task<PrayerCircleDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var circle = await _context.PrayerCircles
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);

        return circle is null ? null : ToDto(circle);
    }

    public async Task<PrayerCircleDto> CreateAsync(
        PrayerCircleRequest request,
        CancellationToken cancellationToken)
    {
        var circle = new PrayerCircle
        {
            Name = request.Name.Trim(),
            Neighborhood = request.Neighborhood.Trim(),
            MeetingSchedule = TrimOrNull(request.MeetingSchedule),
            Address = TrimOrNull(request.Address),
            Description = TrimOrNull(request.Description),
            CreatedAt = DateTime.UtcNow
        };

        _context.PrayerCircles.Add(circle);
        await _context.SaveChangesAsync(cancellationToken);
        return ToDto(circle);
    }

    public async Task<PrayerCircleDto?> UpdateAsync(
        int id,
        PrayerCircleRequest request,
        CancellationToken cancellationToken)
    {
        var circle = await _context.PrayerCircles
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (circle is null)
            return null;

        circle.Name = request.Name.Trim();
        circle.Neighborhood = request.Neighborhood.Trim();
        circle.MeetingSchedule = TrimOrNull(request.MeetingSchedule);
        circle.Address = TrimOrNull(request.Address);
        circle.Description = TrimOrNull(request.Description);
        circle.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return ToDto(circle);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var circle = await _context.PrayerCircles
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (circle is null)
            return false;

        _context.PrayerCircles.Remove(circle);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static PrayerCircleDto ToDto(PrayerCircle circle) =>
        new(
            circle.Id,
            circle.Name,
            circle.Neighborhood,
            circle.MeetingSchedule,
            circle.Address,
            circle.Description);
}
