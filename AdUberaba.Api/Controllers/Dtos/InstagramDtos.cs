namespace AdUberaba.Api.Dtos;

public sealed record InstagramPostDto(
    string Permalink,
    string? Caption,
    string? ImageUrl,
    string? MediaType,
    string? Timestamp,
    bool IsFallback,
    string? Notice);
