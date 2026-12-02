using System.Net.Http.Json;
using System.Text.Json;
using System.Xml;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace AdUberaba.Api.Services.YoutubeService;

public class YoutubeService : IYoutubeService
{
    private const string CacheKey = "youtube-snapshot";
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web);

    private readonly HttpClient _http;
    private readonly IMemoryCache _cache;
    private readonly YoutubeOptions _options;
    private readonly ILogger<YoutubeService> _logger;

    public YoutubeService(
        HttpClient http,
        IMemoryCache cache,
        IOptions<YoutubeOptions> options,
        ILogger<YoutubeService> logger)
    {
        _http = http;
        _cache = cache;
        _options = options.Value;
        _logger = logger;

        _http.BaseAddress = new Uri("https://www.googleapis.com/youtube/v3/");

        // A chave vai no header para nunca aparecer na URL dos logs do HttpClient.
        if (!string.IsNullOrWhiteSpace(_options.ApiKey))
            _http.DefaultRequestHeaders.Add("x-goog-api-key", _options.ApiKey);
    }

    public async Task<YoutubeSnapshot> GetSnapshotAsync(CancellationToken cancellationToken = default)
    {
        var snapshot = await _cache.GetOrCreateAsync(CacheKey, async entry =>
        {
            var fresh = await FetchAsync(cancellationToken);
            var minutes = fresh == YoutubeSnapshot.Empty ? 1 : _options.CacheMinutes;
            entry.AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(minutes);
            return fresh;
        });

        return snapshot ?? YoutubeSnapshot.Empty;
    }

    private async Task<YoutubeSnapshot> FetchAsync(CancellationToken cancellationToken)
    {
        var hasApiKey = !string.IsNullOrWhiteSpace(_options.ApiKey);
        var hasChannelId = _options.ChannelId.StartsWith("UC", StringComparison.Ordinal);

        if (!hasApiKey || !hasChannelId)
        {
            _logger.LogWarning("YouTube não configurado: defina Youtube:ApiKey e Youtube:ChannelId.");
            return YoutubeSnapshot.Empty;
        }

        var videoIds = await GetRecentVideoIdsAsync(cancellationToken);
        if (videoIds.Count == 0)
            return YoutubeSnapshot.Empty;

        var videos = await GetVideosAsync(videoIds, cancellationToken);
        return BuildSnapshot(videos);
    }

    // A playlist de uploads de um canal tem o mesmo ID do canal trocando "UC" por "UU".
    // playlistItems.list custa 1 unidade de quota (search.list custaria 100).
    private async Task<List<string>> GetRecentVideoIdsAsync(CancellationToken cancellationToken)
    {
        var uploadsPlaylistId = "UU" + _options.ChannelId[2..];
        var url = $"playlistItems?part=contentDetails&maxResults=15&playlistId={uploadsPlaylistId}";

        var response = await _http.GetAsync(url, cancellationToken);
        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("YouTube playlistItems retornou {Status}.", response.StatusCode);
            return new List<string>();
        }

        var body = await response.Content.ReadFromJsonAsync<YtPlaylistResponse>(JsonOptions, cancellationToken);
        return body?.Items?.Select(item => item.ContentDetails.VideoId).ToList() ?? new List<string>();
    }

    private async Task<List<YtVideo>> GetVideosAsync(List<string> videoIds, CancellationToken cancellationToken)
    {
        var ids = string.Join(",", videoIds);
        var response = await _http.GetAsync($"videos?part=snippet,contentDetails&id={ids}", cancellationToken);

        if (!response.IsSuccessStatusCode)
        {
            _logger.LogWarning("YouTube videos retornou {Status}.", response.StatusCode);
            return new List<YtVideo>();
        }

        var body = await response.Content.ReadFromJsonAsync<YtVideosResponse>(JsonOptions, cancellationToken);
        return body?.Items ?? new List<YtVideo>();
    }

    private YoutubeSnapshot BuildSnapshot(List<YtVideo> videos)
    {
        var minDuration = TimeSpan.FromMinutes(_options.MinDurationMinutes);

        var live = videos.FirstOrDefault(IsLive);
        var last = videos
            .Where(video => IsFinishedVideo(video, minDuration))
            .OrderByDescending(video => video.Snippet.PublishedAt)
            .FirstOrDefault();

        return new YoutubeSnapshot(ToDto(live, true), ToDto(last, false));
    }

    private static bool IsLive(YtVideo video) =>
        video.Snippet.LiveBroadcastContent == "live";

    // Exclui transmissões ao vivo/agendadas e vídeos curtos (shorts, trechos).
    private static bool IsFinishedVideo(YtVideo video, TimeSpan minDuration)
    {
        var isNotLiveOrUpcoming = video.Snippet.LiveBroadcastContent == "none";
        var isLongEnough = ParseDuration(video.ContentDetails.Duration) >= minDuration;

        return isNotLiveOrUpcoming && isLongEnough;
    }

    private static TimeSpan ParseDuration(string? isoDuration) =>
        string.IsNullOrEmpty(isoDuration) ? TimeSpan.Zero : XmlConvert.ToTimeSpan(isoDuration);

    private static YoutubeVideoDto? ToDto(YtVideo? video, bool isLive)
    {
        if (video is null)
            return null;

        return new YoutubeVideoDto(
            video.Id,
            video.Snippet.Title,
            video.Snippet.PublishedAt,
            $"https://www.youtube.com/watch?v={video.Id}",
            $"https://i.ytimg.com/vi/{video.Id}/hqdefault.jpg",
            isLive);
    }

}