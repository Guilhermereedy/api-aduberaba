using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Settings;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;

namespace AdUberaba.Api.Services.Instagram;

public sealed class InstagramFeedService : IInstagramFeedService
{
    private const string CacheKey = "instagram-latest-post";

    private readonly HttpClient _httpClient;
    private readonly IMemoryCache _cache;
    private readonly InstagramOptions _options;

    public InstagramFeedService(
        HttpClient httpClient,
        IMemoryCache cache,
        IOptions<InstagramOptions> options)
    {
        _httpClient = httpClient;
        _cache = cache;
        _options = options.Value;
    }

    public async Task<InstagramPostDto> GetLatestAsync(CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.InstagramUserId)
            || string.IsNullOrWhiteSpace(_options.AccessToken))
        {
            return CreateFallback(
                "O feed automático ainda não foi configurado; exibindo a publicação informada manualmente.");
        }

        if (_cache.TryGetValue(CacheKey, out InstagramPostDto? cachedPost)
            && cachedPost is not null)
        {
            return cachedPost;
        }

        var apiVersion = _options.ApiVersion.Trim();
        if (!apiVersion.StartsWith("v", StringComparison.OrdinalIgnoreCase))
            apiVersion = "v" + apiVersion;

        var fields = "id,caption,media_type,media_url,permalink,thumbnail_url,timestamp";
        var url =
            $"https://graph.facebook.com/{Uri.EscapeDataString(apiVersion)}/"
            + $"{Uri.EscapeDataString(_options.InstagramUserId)}/media"
            + $"?fields={Uri.EscapeDataString(fields)}&limit=1";

        using var request = new HttpRequestMessage(HttpMethod.Get, url);
        request.Headers.Authorization =
            new AuthenticationHeaderValue("Bearer", _options.AccessToken);

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.SendAsync(request, cancellationToken);
        }
        catch (HttpRequestException)
        {
            throw new InstagramApiException("NETWORK_ERROR");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new InstagramApiException("TIMEOUT");
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
                throw new InstagramApiException($"HTTP_{(int)response.StatusCode}");

            InstagramMediaResponse? mediaResponse;
            try
            {
                mediaResponse = await response.Content.ReadFromJsonAsync<InstagramMediaResponse>(
                    cancellationToken: cancellationToken);
            }
            catch (JsonException)
            {
                throw new InstagramApiException("INVALID_RESPONSE");
            }

            if (mediaResponse is null || mediaResponse.Error.HasValue)
                throw new InstagramApiException("META_API_ERROR");

            var media = mediaResponse.Data?.FirstOrDefault();
            if (media is null || string.IsNullOrWhiteSpace(media.Permalink))
            {
                var fallbackPost = CreateFallback(
                    "A API da Meta não retornou publicações; exibindo o link informado manualmente.");
                Cache(fallbackPost);
                return fallbackPost;
            }

            var imageUrl = string.Equals(media.MediaType, "VIDEO", StringComparison.OrdinalIgnoreCase)
                ? media.ThumbnailUrl
                : media.MediaUrl ?? media.ThumbnailUrl;

            var latestPost = new InstagramPostDto(
                media.Permalink,
                media.Caption,
                imageUrl,
                media.MediaType,
                media.Timestamp,
                false,
                null);
            Cache(latestPost);
            return latestPost;
        }
    }

    private InstagramPostDto CreateFallback(string notice) =>
        new(
            _options.FallbackPostUrl,
            null,
            null,
            null,
            null,
            true,
            notice);

    private void Cache(InstagramPostDto post) =>
        _cache.Set(CacheKey, post, TimeSpan.FromMinutes(15));

    private sealed class InstagramMediaResponse
    {
        [JsonPropertyName("data")]
        public List<InstagramMedia>? Data { get; set; } = new();

        [JsonPropertyName("error")]
        public JsonElement? Error { get; set; }
    }

    private sealed class InstagramMedia
    {
        [JsonPropertyName("permalink")]
        public string? Permalink { get; set; }

        [JsonPropertyName("caption")]
        public string? Caption { get; set; }

        [JsonPropertyName("media_type")]
        public string? MediaType { get; set; }

        [JsonPropertyName("media_url")]
        public string? MediaUrl { get; set; }

        [JsonPropertyName("thumbnail_url")]
        public string? ThumbnailUrl { get; set; }

        [JsonPropertyName("timestamp")]
        public string? Timestamp { get; set; }
    }
}

public sealed class InstagramApiException : Exception
{
    public InstagramApiException(string providerStatus)
        : base("Não foi possível consultar a API do Instagram.")
    {
        ProviderStatus = providerStatus;
    }

    public string ProviderStatus { get; }
}
