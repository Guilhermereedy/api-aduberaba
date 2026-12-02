using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.Instagram;

public interface IInstagramFeedService
{
    Task<InstagramPostDto> GetLatestAsync(CancellationToken cancellationToken);
}
