namespace AdUberaba.Api.Dtos;

public sealed record YoutubeVideoDto(
    string VideoId,
    string Title,
    DateTimeOffset PublishedAt,
    string Url,
    string ThumbnailUrl,
    bool IsLive);

public sealed record YoutubeSnapshot(
    YoutubeVideoDto? Live,
    YoutubeVideoDto? Last)
{
    public static YoutubeSnapshot Empty { get; } = new(null, null);
}

public sealed record NextServiceDto(
    string Title,
    string EventType,
    DateTimeOffset Start);

public sealed record HomeServicesDto(
    YoutubeVideoDto? Live,
    YoutubeVideoDto? LastService,
    NextServiceDto? NextService);
