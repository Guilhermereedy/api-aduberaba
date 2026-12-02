using AdUberaba.Api.Data;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace AdUberaba.Api.Services.FieldAgenda;

public sealed class FieldAgendaService : IFieldAgendaService
{
    private readonly AdUberabaContext _context;

    public FieldAgendaService(AdUberabaContext context)
    {
        _context = context;
    }

    public async Task<IReadOnlyList<FieldAgendaDto>> GetAllAsync(
        int? year,
        CancellationToken cancellationToken)
    {
        var query = _context.FieldAgendaEvents.AsNoTracking();
        if (year.HasValue)
            query = query.Where(fieldEvent => fieldEvent.StartDate.Year == year.Value);

        var events = await query
            .OrderBy(fieldEvent => fieldEvent.StartDate)
            .ToListAsync(cancellationToken);
        return events.Select(ToDto).ToList();
    }

    public async Task<FieldAgendaDto?> GetByIdAsync(
        int id,
        CancellationToken cancellationToken)
    {
        var fieldEvent = await _context.FieldAgendaEvents
            .AsNoTracking()
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        return fieldEvent is null ? null : ToDto(fieldEvent);
    }

    public async Task<FieldAgendaDto> CreateAsync(
        FieldAgendaRequest request,
        CancellationToken cancellationToken)
    {
        var fieldEvent = new FieldAgendaEvent
        {
            Title = request.Title.Trim(),
            Description = TrimOrNull(request.Description),
            StartDate = request.StartDate!.Value,
            EndDate = request.EndDate,
            Location = TrimOrNull(request.Location),
            CreatedAt = DateTime.UtcNow
        };

        _context.FieldAgendaEvents.Add(fieldEvent);
        await _context.SaveChangesAsync(cancellationToken);
        return ToDto(fieldEvent);
    }

    public async Task<FieldAgendaDto?> UpdateAsync(
        int id,
        FieldAgendaRequest request,
        CancellationToken cancellationToken)
    {
        var fieldEvent = await _context.FieldAgendaEvents
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (fieldEvent is null)
            return null;

        fieldEvent.Title = request.Title.Trim();
        fieldEvent.Description = TrimOrNull(request.Description);
        fieldEvent.StartDate = request.StartDate!.Value;
        fieldEvent.EndDate = request.EndDate;
        fieldEvent.Location = TrimOrNull(request.Location);
        fieldEvent.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);
        return ToDto(fieldEvent);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken cancellationToken)
    {
        var fieldEvent = await _context.FieldAgendaEvents
            .SingleOrDefaultAsync(item => item.Id == id, cancellationToken);
        if (fieldEvent is null)
            return false;

        _context.FieldAgendaEvents.Remove(fieldEvent);
        await _context.SaveChangesAsync(cancellationToken);
        return true;
    }

    private static string? TrimOrNull(string? value) =>
        string.IsNullOrWhiteSpace(value) ? null : value.Trim();

    private static FieldAgendaDto ToDto(FieldAgendaEvent fieldEvent) =>
        new(
            fieldEvent.Id,
            fieldEvent.Title,
            fieldEvent.Description,
            fieldEvent.StartDate,
            fieldEvent.EndDate,
            fieldEvent.Location);
}
