namespace AdUberaba.Api.Models;

public sealed class PrayerRequest
{
    public int Id { get; set; }

    public string? Name { get; set; }

    public string? Email { get; set; }

    public string? Phone { get; set; }

    public int? CongregationId { get; set; }

    public Congregation? Congregation { get; set; }

    public string Message { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
