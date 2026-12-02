using System.ComponentModel.DataAnnotations;

namespace AdUberaba.Api.Dtos;

public sealed class GeocodeAddressRequest
{
    [Required, StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(2, MinimumLength = 2)]
    public string State { get; set; } = string.Empty;

    [StringLength(9), RegularExpression(@"^[0-9]{5}-?[0-9]{3}$")]
    public string? Cep { get; set; }
}

public sealed record GeocodedAddressDto(
    decimal Latitude,
    decimal Longitude,
    string FormattedAddress);
