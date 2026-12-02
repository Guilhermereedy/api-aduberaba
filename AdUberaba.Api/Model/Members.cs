using System.ComponentModel.DataAnnotations.Schema;

namespace AdUberaba.Api.Models;

public class Member
{
    public int Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public string Cpf { get; set; } = string.Empty;
    public string DocumentId { get; set; } = string.Empty;
    public string Cep { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string State { get; set; } = string.Empty;
    public int CongregationId { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public DateTime? UpdatedAt { get; set; }
    public Congregation Congregation { get; set; } = null!;
    public ICollection<MemberDocument> Documents { get; set; } = new List<MemberDocument>();

    [NotMapped]
    public string FullName => $"{FirstName} {LastName}".Trim();
}
