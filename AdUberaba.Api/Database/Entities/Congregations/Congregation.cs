using Aduberaba.Data.Entities;
using System.ComponentModel.DataAnnotations.Schema;

namespace AdUberaba.Api.Models;

public class Congregation
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Address { get; set; } = string.Empty;

    public string? Neighborhood { get; set; }

    public string City { get; set; } = string.Empty;

    public string State { get; set; } = string.Empty;

    public string? Cep { get; set; }

    public decimal? Latitude { get; set; }

    public decimal? Longitude { get; set; }

    public string? Phone { get; set; }

    public string? Responsible { get; set; }

    public string? ServiceTime { get; set; }

    public string? YoutubeChannel { get; set; }

    public string? InstagramAccount { get; set; }

    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navegação
    public ICollection<Member> Members { get; set; } = new List<Member>();

    public virtual ICollection<User> Users { get; set; } = new List<User>();

    public ICollection<PrayerRequest> PrayerRequests { get; set; } = new List<PrayerRequest>();

    [NotMapped]
    public int MemberCount { get; set; }
}