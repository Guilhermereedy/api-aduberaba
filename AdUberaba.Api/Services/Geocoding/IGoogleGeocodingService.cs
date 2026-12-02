using AdUberaba.Api.Dtos;

namespace AdUberaba.Api.Services.Geocoding;

public interface IGoogleGeocodingService
{
    Task<GeocodedAddressDto?> GeocodeAsync(
        GeocodeAddressRequest request,
        CancellationToken cancellationToken);
}
