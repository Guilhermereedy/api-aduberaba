using System.ComponentModel.DataAnnotations;

namespace AdUberaba.Api.Dtos;

public sealed class FieldAgendaRequest : IValidatableObject
{
    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [StringLength(1000)]
    public string? Description { get; set; }

    [Required, Range(typeof(DateTime), "2000-01-01", "2100-12-31")]
    public DateTime? StartDate { get; set; }

    [Range(typeof(DateTime), "2000-01-01", "2100-12-31")]
    public DateTime? EndDate { get; set; }

    [StringLength(200)]
    public string? Location { get; set; }

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate.Value.Date < StartDate.Value.Date)
        {
            yield return new ValidationResult(
                "A data final não pode ser anterior à data inicial.",
                new[] { nameof(EndDate) });
        }
    }
}

public sealed record FieldAgendaDto(
    int Id,
    string Title,
    string? Description,
    DateTime StartDate,
    DateTime? EndDate,
    string? Location);
