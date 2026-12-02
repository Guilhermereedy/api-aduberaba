using AdUberaba.Api.Services.YoutubeService;
using AdUberaba.Api.Dtos;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/services")]
public class ServicesController : ControllerBase
{
    private readonly IYoutubeService _youtube;
    private readonly IScheduleService _schedule;
    private readonly ILogger<ServicesController> _logger;

    public ServicesController(
        IYoutubeService youtube,
        IScheduleService schedule,
        ILogger<ServicesController> logger)
    {
        _youtube = youtube;
        _schedule = schedule;
        _logger = logger;
    }

    [HttpGet("home")]
    public async Task<ActionResult<HomeServicesDto>> GetHome(
        CancellationToken cancellationToken)
    {
        try
        {
            var youtube = await _youtube.GetSnapshotAsync(cancellationToken);
            var nextService = _schedule.GetNext(DateTimeOffset.UtcNow);

            return Ok(new HomeServicesDto(
                youtube.Live,
                youtube.Last,
                nextService));
        }
        catch (Exception exception)
        {
            _logger.LogError(exception, "Falha ao carregar os dados da página inicial.");
            return Problem(
                title: "Não foi possível carregar os dados da página inicial.",
                statusCode: StatusCodes.Status503ServiceUnavailable);
        }
    }
}
