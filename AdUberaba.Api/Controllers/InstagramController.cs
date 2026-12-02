using AdUberaba.Api.Dtos;
using AdUberaba.Api.Services.Instagram;
using Microsoft.AspNetCore.Mvc;

namespace AdUberaba.Api.Controllers;

[ApiController]
[Route("api/social/instagram")]
public sealed class InstagramController : ControllerBase
{
    private readonly IInstagramFeedService _instagramFeed;
    private readonly ILogger<InstagramController> _logger;

    public InstagramController(
        IInstagramFeedService instagramFeed,
        ILogger<InstagramController> logger)
    {
        _instagramFeed = instagramFeed;
        _logger = logger;
    }

    [HttpGet("latest")]
    public async Task<ActionResult<InstagramPostDto>> GetLatest(
        CancellationToken cancellationToken)
    {
        try
        {
            return Ok(await _instagramFeed.GetLatestAsync(cancellationToken));
        }
        catch (InstagramApiException exception)
        {
            _logger.LogWarning(
                "Instagram Graph API falhou com status {ProviderStatus}.",
                exception.ProviderStatus);
            return StatusCode(
                StatusCodes.Status502BadGateway,
                new ProblemDetails
                {
                    Title = "Não foi possível carregar a publicação do Instagram."
                });
        }
    }
}
