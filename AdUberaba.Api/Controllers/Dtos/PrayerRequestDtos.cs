using System.ComponentModel.DataAnnotations;

namespace AdUberaba.Api.Dtos;

public sealed class CreatePrayerRequest
{
    [StringLength(150)]
    public string? Name { get; set; }

    [EmailAddress, StringLength(254)]
    public string? Email { get; set; }

    [StringLength(20)]
    public string? Phone { get; set; }

    [Range(1, int.MaxValue)]
    public int? CongregationId { get; set; }

    [Required, StringLength(800, MinimumLength = 5)]
    public string Message { get; set; } = string.Empty;
}

public sealed record PrayerRequestDto(
    int Id,
    string? Name,
    string? Email,
    string? Phone,
    int? CongregationId,
    string? CongregationName,
    string Message,
    DateTime CreatedAt);
