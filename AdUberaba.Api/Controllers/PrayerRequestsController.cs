using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services;
using AdUberaba.Api.Services.PrayerRequests;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/prayer-requests")]
public sealed class PrayerRequestsController : ControllerBase
{
    private readonly IPrayerRequestService _prayerRequests;

    public PrayerRequestsController(IPrayerRequestService prayerRequests)
    {
        _prayerRequests = prayerRequests;
    }

    [HttpGet]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<IReadOnlyList<PrayerRequestDto>>> GetAll(
        CancellationToken cancellationToken) =>
        Ok(await _prayerRequests.GetAllAsync(cancellationToken));

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> Create(
        CreatePrayerRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            await _prayerRequests.CreateAsync(request, cancellationToken);
            return Accepted();
        }
        catch (ResourceNotFoundException exception)
        {
            return NotFound(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "minister,admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        var deleted = await _prayerRequests.DeleteAsync(id, cancellationToken);
        return deleted ? NoContent() : NotFound();
    }
}
