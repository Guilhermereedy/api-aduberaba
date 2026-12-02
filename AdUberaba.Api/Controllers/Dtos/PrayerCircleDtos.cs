using System.ComponentModel.DataAnnotations;

namespace AdUberaba.Api.Dtos;

public sealed class PrayerCircleRequest
{
    [Required, StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string Neighborhood { get; set; } = string.Empty;

    [StringLength(100)]
    public string? MeetingSchedule { get; set; }

    [StringLength(250)]
    public string? Address { get; set; }

    [StringLength(500)]
    public string? Description { get; set; }
}

public sealed record PrayerCircleDto(
    int Id,
    string Name,
    string Neighborhood,
    string? MeetingSchedule,
    string? Address,
    string? Description);
