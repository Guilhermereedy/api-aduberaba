using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services.FieldAgenda;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/field-agenda")]
public sealed class FieldAgendaController : ControllerBase
{
    private readonly IFieldAgendaService _fieldAgenda;

    public FieldAgendaController(IFieldAgendaService fieldAgenda)
    {
        _fieldAgenda = fieldAgenda;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<FieldAgendaDto>>> GetAll(
        [FromQuery] int? year,
        CancellationToken cancellationToken)
    {
        if (year.HasValue && (year.Value < 2000 || year.Value > 2100))
            return BadRequest(new ProblemDetails { Title = "Informe um ano válido." });

        return Ok(await _fieldAgenda.GetAllAsync(year, cancellationToken));
    }

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<FieldAgendaDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var fieldEvent = await _fieldAgenda.GetByIdAsync(id, cancellationToken);
        return fieldEvent is null ? NotFound() : Ok(fieldEvent);
    }

    [HttpPost]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<FieldAgendaDto>> Create(
        FieldAgendaRequest request,
        CancellationToken cancellationToken)
    {
        var fieldEvent = await _fieldAgenda.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = fieldEvent.Id }, fieldEvent);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<FieldAgendaDto>> Update(
        int id,
        FieldAgendaRequest request,
        CancellationToken cancellationToken)
    {
        var fieldEvent = await _fieldAgenda.UpdateAsync(id, request, cancellationToken);
        return fieldEvent is null ? NotFound() : Ok(fieldEvent);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "minister,admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _fieldAgenda.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
