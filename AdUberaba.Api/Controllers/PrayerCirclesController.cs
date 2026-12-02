using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services.PrayerCircles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/prayer-circles")]
public sealed class PrayerCirclesController : ControllerBase
{
    private readonly IPrayerCircleService _prayerCircles;

    public PrayerCirclesController(IPrayerCircleService prayerCircles)
    {
        _prayerCircles = prayerCircles;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<PrayerCircleDto>>> GetAll(
        CancellationToken cancellationToken) =>
        Ok(await _prayerCircles.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<PrayerCircleDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var circle = await _prayerCircles.GetByIdAsync(id, cancellationToken);
        return circle is null ? NotFound() : Ok(circle);
    }

    [HttpPost]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<PrayerCircleDto>> Create(
        PrayerCircleRequest request,
        CancellationToken cancellationToken)
    {
        var circle = await _prayerCircles.CreateAsync(request, cancellationToken);
        return CreatedAtAction(nameof(GetById), new { id = circle.Id }, circle);
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<PrayerCircleDto>> Update(
        int id,
        PrayerCircleRequest request,
        CancellationToken cancellationToken)
    {
        var circle = await _prayerCircles.UpdateAsync(id, request, cancellationToken);
        return circle is null ? NotFound() : Ok(circle);
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "minister,admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _prayerCircles.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
