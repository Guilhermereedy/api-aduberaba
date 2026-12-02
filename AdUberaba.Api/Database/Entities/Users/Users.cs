using AdUberaba.Api.Models;

namespace Aduberaba.Data.Entities;

public class User
{
    public int Id { get; set; }

    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string PasswordHash { get; set; } = string.Empty;

    // admin | minister | member
    public string Role { get; set; } = "member";

    public string FirstName { get; set; } = string.Empty;

    public string LastName { get; set; } = string.Empty;

    public string? Cpf { get; set; }

    public string? Phone { get; set; }

    public DateTime? BirthDate { get; set; }

    public bool IsMarried { get; set; }

    public string? Cargo { get; set; }

    public int? CongregationId { get; set; }

    public bool IsActive { get; set; } = true;

    public bool MustChangePassword { get; set; }

    public DateTime? TemporaryPasswordExpiresAt { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime? UpdatedAt { get; set; }

    // Navegação
    public virtual Congregation? Congregation { get; set; }
    public virtual ICollection<MinisterDocument> Documents { get; set; } = new HashSet<MinisterDocument>();
}