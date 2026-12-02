using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services;
using AdUberaba.Api.Services.Congregations;
using AdUberaba.Api.Services.Geocoding;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/congregations")]
public sealed class CongregationsController : ControllerBase
{
    private readonly ICongregationService _congregations;
    private readonly IGoogleGeocodingService _geocoding;
    private readonly ILogger<CongregationsController> _logger;

    public CongregationsController(
        ICongregationService congregations,
        IGoogleGeocodingService geocoding,
        ILogger<CongregationsController> logger)
    {
        _congregations = congregations;
        _geocoding = geocoding;
        _logger = logger;
    }

    [HttpGet]
    [AllowAnonymous]
    public async Task<ActionResult<IReadOnlyList<CongregationDto>>> GetAll(
        CancellationToken cancellationToken) =>
        Ok(await _congregations.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    [AllowAnonymous]
    public async Task<ActionResult<CongregationDto>> GetById(
        int id,
        CancellationToken cancellationToken)
    {
        var congregation = await _congregations.GetByIdAsync(id, cancellationToken);
        return congregation is null ? NotFound() : Ok(congregation);
    }

    [HttpGet("geocode")]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<GeocodedAddressDto>> Geocode(
        [FromQuery] GeocodeAddressRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var result = await _geocoding.GeocodeAsync(request, cancellationToken);
            return result is null
                ? NotFound(new ProblemDetails { Title = "Endereço não encontrado no Google Maps." })
                : Ok(result);
        }
        catch (GeocodingNotConfiguredException)
        {
            return StatusCode(
                StatusCodes.Status503ServiceUnavailable,
                new ProblemDetails
                {
                    Title = "A busca de endereço ainda não está configurada no servidor."
                });
        }
        catch (GeocodingProviderException exception)
        {
            _logger.LogWarning(
                "Google Geocoding falhou com status {ProviderStatus}.",
                exception.ProviderStatus);
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new ProblemDetails
                {
                    Title = "Não foi possível consultar o Google Maps. Tente novamente."
                });
        }
    }

    [HttpPost]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<CongregationDto>> Create(
        CongregationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var congregation = await _congregations.CreateAsync(request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = congregation.Id }, congregation);
        }
        catch (ResourceConflictException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = "minister,admin")]
    public async Task<ActionResult<CongregationDto>> Update(
        int id,
        CongregationRequest request,
        CancellationToken cancellationToken)
    {
        try
        {
            var congregation = await _congregations.UpdateAsync(id, request, cancellationToken);
            return congregation is null ? NotFound() : Ok(congregation);
        }
        catch (ResourceConflictException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "minister,admin")]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken)
    {
        try
        {
            var deleted = await _congregations.DeleteAsync(id, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }
        catch (ResourceConflictException exception)
        {
            return Conflict(new ProblemDetails { Title = exception.Message });
        }
    }
}
