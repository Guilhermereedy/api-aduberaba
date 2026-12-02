namespace AdUberaba.Api.Models;

public sealed class PrayerCircle
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Neighborhood { get; set; } = string.Empty;

    public string? MeetingSchedule { get; set; }

    public string? Address { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }
}
