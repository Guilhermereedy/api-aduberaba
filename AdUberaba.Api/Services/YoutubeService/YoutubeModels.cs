using System.Text.Json.Serialization;

namespace AdUberaba.Api.Services.YoutubeService;

public sealed class YoutubeOptions
{
    public string ApiKey { get; set; } = string.Empty;
    public string ChannelId { get; set; } = string.Empty;
    public int CacheMinutes { get; set; } = 15;
    public int MinDurationMinutes { get; set; } = 15;
}

public sealed class YtPlaylistResponse
{
    public List<YtPlaylistItem> Items { get; set; } = new();
}

public sealed class YtPlaylistItem
{
    public YtPlaylistContentDetails ContentDetails { get; set; } = new();
}

public sealed class YtPlaylistContentDetails
{
    public string VideoId { get; set; } = string.Empty;
}

public sealed class YtVideosResponse
{
    public List<YtVideo> Items { get; set; } = new();
}

public sealed class YtVideo
{
    public string Id { get; set; } = string.Empty;
    public YtVideoSnippet Snippet { get; set; } = new();
    public YtVideoContentDetails ContentDetails { get; set; } = new();
}

public sealed class YtVideoSnippet
{
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset PublishedAt { get; set; }
    public string LiveBroadcastContent { get; set; } = "none";
}

public sealed class YtVideoContentDetails
{
    public string Duration { get; set; } = string.Empty;
}
