using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.FieldAgenda;

public interface IFieldAgendaService
{
    Task<IReadOnlyList<FieldAgendaDto>> GetAllAsync(
        int? year,
        CancellationToken cancellationToken);

    Task<FieldAgendaDto?> GetByIdAsync(int id, CancellationToken cancellationToken);

    Task<FieldAgendaDto> CreateAsync(
        FieldAgendaRequest request,
        CancellationToken cancellationToken);

    Task<FieldAgendaDto?> UpdateAsync(
        int id,
        FieldAgendaRequest request,
        CancellationToken cancellationToken);

    Task<bool> DeleteAsync(int id, CancellationToken cancellationToken);
}
