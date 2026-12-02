using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using AdUberaba.Api.Dtos;
using AdUberaba.Api.Settings;
using Microsoft.Extensions.Options;

namespace AdUberaba.Api.Services.Geocoding;

public sealed class GoogleGeocodingService : IGoogleGeocodingService
{
    private const string GeocodingEndpoint =
        "https://maps.googleapis.com/maps/api/geocode/json";

    private readonly HttpClient _httpClient;
    private readonly GoogleMapsOptions _options;

    public GoogleGeocodingService(
        HttpClient httpClient,
        IOptions<GoogleMapsOptions> options)
    {
        _httpClient = httpClient;
        _options = options.Value;
    }

    public async Task<GeocodedAddressDto?> GeocodeAsync(
        GeocodeAddressRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
            throw new GeocodingNotConfiguredException();

        var address = string.Join(", ", new[]
        {
            request.Address.Trim(),
            request.City.Trim(),
            request.State.Trim().ToUpperInvariant(),
            request.Cep?.Trim(),
            "Brazil"
        }.Where(part => !string.IsNullOrWhiteSpace(part)));

        var query = new Dictionary<string, string>
        {
            ["address"] = address,
            ["components"] = "country:BR",
            ["language"] = "pt-BR",
            ["key"] = _options.ApiKey
        };
        var requestUri = GeocodingEndpoint + "?" + string.Join(
            "&",
            query.Select(parameter =>
                $"{Uri.EscapeDataString(parameter.Key)}={Uri.EscapeDataString(parameter.Value)}"));

        HttpResponseMessage response;
        try
        {
            response = await _httpClient.GetAsync(requestUri, cancellationToken);
        }
        catch (HttpRequestException)
        {
            throw new GeocodingProviderException("NETWORK_ERROR");
        }
        catch (TaskCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            throw new GeocodingProviderException("TIMEOUT");
        }

        using (response)
        {
            if (!response.IsSuccessStatusCode)
                throw new GeocodingProviderException("HTTP_ERROR");

            GoogleGeocodingResponse? result;
            try
            {
                result = await response.Content.ReadFromJsonAsync<GoogleGeocodingResponse>(
                    cancellationToken: cancellationToken);
            }
            catch (JsonException)
            {
                throw new GeocodingProviderException("INVALID_RESPONSE");
            }

            if (result is null)
                throw new GeocodingProviderException("EMPTY_RESPONSE");

            if (result.Status == "ZERO_RESULTS")
                return null;

            if (result.Status != "OK" || result.Results is null || result.Results.Count == 0)
                throw new GeocodingProviderException(result.Status);

            var firstResult = result.Results[0];
            var location = firstResult.Geometry?.Location;
            if (location is null)
                throw new GeocodingProviderException("INVALID_LOCATION");

            return new GeocodedAddressDto(
                location.Latitude,
                location.Longitude,
                firstResult.FormattedAddress ?? address);
        }
    }

    private sealed class GoogleGeocodingResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } = string.Empty;

        [JsonPropertyName("results")]
        public List<GoogleGeocodingResult>? Results { get; set; } = new();
    }

    private sealed class GoogleGeocodingResult
    {
        [JsonPropertyName("formatted_address")]
        public string? FormattedAddress { get; set; }

        [JsonPropertyName("geometry")]
        public GoogleGeometry? Geometry { get; set; } = new();
    }

    private sealed class GoogleGeometry
    {
        [JsonPropertyName("location")]
        public GoogleLocation? Location { get; set; } = new();
    }

    private sealed class GoogleLocation
    {
        [JsonPropertyName("lat")]
        public decimal Latitude { get; set; }

        [JsonPropertyName("lng")]
        public decimal Longitude { get; set; }
    }
}

public sealed class GeocodingNotConfiguredException : Exception
{
    public GeocodingNotConfiguredException()
        : base("A chave do Google Maps não foi configurada.")
    {
    }
}

public sealed class GeocodingProviderException : Exception
{
    public GeocodingProviderException(string providerStatus)
        : base("Não foi possível consultar o serviço de geocodificação.")
    {
        ProviderStatus = providerStatus;
    }

    public string ProviderStatus { get; }
}
