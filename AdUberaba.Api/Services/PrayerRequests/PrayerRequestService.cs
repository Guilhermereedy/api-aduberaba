using AdUberaba.Api.Data;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using AdUberaba.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace AdUberaba.Api.Services.PrayerRequests;

public sealed class PrayerRequestService : IPrayerRequestService
{
    private readonly AdUberabaContext _context;

    public PrayerRequestService(AdUberabaContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<PrayerRequestDto>> GetAllAsync(
        CancellationToken cancellationToken)
    {
        var requests = await _context.PrayerRequests
            .AsNoTracking()
            .Include(request => request.Congregation)
            .OrderByDescending(request => request.CreatedAt)
            .ToListAsync(cancellationToken);

        return requests.Select(ToDto).ToList();
    }

    public async Task CreateAsync(
        CreatePrayerRequest request,
        CancellationToken cancellationToken)
    {
        if (request.CongregationId.HasValue
            && !await _context.Congregations.AnyAsync(
                congregation => congregation.Id == request.CongregationId.Value,
                cancellationToken))
        {
            throw new ResourceNotFoundException("A congregação informada não foi encontrada.");
        }

        var prayerRequest = new PrayerRequest
        {
            Name = TrimOrNull(request.Name),
            Email = TrimOrNull(request.Email),
            Phone = TrimOrNull(request.Phone),
            CongregationId = request.CongregationId,
            Message = request.Message.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        _context.PrayerRequests.Add(prayerRequest);
        await _context.SaveChangesAsync(cancellationToken);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var request = await _context.PrayerRequests
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (request is null)
            return false;

        _context.PrayerRequests.Remove(request);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static PrayerRequestDto ToDto(PrayerRequest request) =>
        new(
            request.Id,
            request.Name,
            request.Email,
            request.Phone,
            request.CongregationId,
            request.Congregation?.Name,
            request.Message,
            request.CreatedAt);
}
