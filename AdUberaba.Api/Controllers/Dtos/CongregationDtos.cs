using System.ComponentModel.DataAnnotations;

namespace AdUberaba.Api.Dtos;

public sealed class CongregationRequest
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(250)]
    public string Address { get; set; } = string.Empty;

    [StringLength(100)]
    public string? Neighborhood { get; set; }

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(2, MinimumLength = 2)]
    public string State { get; set; } = string.Empty;

    [Required, StringLength(9), RegularExpression(@"^[0-9]{5}-?[0-9]{3}$", ErrorMessage = "Informe um CEP válido.")]
    public string? Cep { get; set; }

    [Range(-90, 90)]
    public decimal? Latitude { get; set; }

    [Range(-180, 180)]
    public decimal? Longitude { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [StringLength(150)]
    public string? Responsible { get; set; }

    [StringLength(200)]
    public string? ServiceTime { get; set; }

    [StringLength(250)]
    public string? YoutubeChannel { get; set; }

    [StringLength(250)]
    public string? InstagramAccount { get; set; }

    public bool IsActive { get; set; } = true;
}

public sealed record CongregationDto(
    int Id,
    string Name,
    string Address,
    string? Neighborhood,
    string City,
    string State,
    string? Cep,
    decimal Latitude,
    decimal Longitude,
    string Phone,
    string Responsible,
    string ServiceTime,
    string? YoutubeChannel,
    string? InstagramAccount,
    int MemberCount);
