using System.Threading;
using System.Threading.Tasks;
using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.YoutubeService;

public interface IYoutubeService
{
    Task<YoutubeSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default);
}

