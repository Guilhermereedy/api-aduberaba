using System.ComponentModel.DataAnnotations;

namespace AdUberaba.Api.Dtos;

public sealed class MemberRequest
{
    [Required, StringLength(100)]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(150)]
    public string LastName { get; set; } = string.Empty;

    [Required, StringLength(20)]
    public string Phone { get; set; } = string.Empty;

    [Required, StringLength(14)]
    [CustomValidation(typeof(MemberRequest), nameof(ValidateCpf))]
    public string Cpf { get; set; } = string.Empty;

    [EmailAddress, StringLength(254)]
    public string? Email { get; set; }

    [Required, StringLength(50)]
    public string DocumentId { get; set; } = string.Empty;

    [Required, StringLength(9), RegularExpression(@"^[0-9]{5}-?[0-9]{3}$", ErrorMessage = "Informe um CEP válido.")]
    public string Cep { get; set; } = string.Empty;

    [Required, StringLength(200)]
    public string Address { get; set; } = string.Empty;

    [Required, StringLength(100)]
    public string City { get; set; } = string.Empty;

    [Required, StringLength(2, MinimumLength = 2)]
    public string State { get; set; } = string.Empty;

    [Range(1, int.MaxValue)]
    public int CongregationId { get; set; }

    public bool Status { get; set; } = true;

    public static ValidationResult? ValidateCpf(object? value, ValidationContext context)
    {
        if (value is not string cpf || string.IsNullOrWhiteSpace(cpf))
            return ValidationResult.Success;

        if (cpf.Any(character =>
            !(character is >= '0' and <= '9') && character != '.' && character != '-'))
            return InvalidCpf();

        var digits = new string(cpf.Where(character => character is >= '0' and <= '9').ToArray());
        if (digits.Length != 11 || digits.All(digit => digit == digits[0]))
            return InvalidCpf();

        var firstDigit = CalculateCpfDigit(digits, 9, 10);
        if (digits[9] - '0' != firstDigit)
            return InvalidCpf();

        var secondDigit = CalculateCpfDigit(digits, 10, 11);
        return digits[10] - '0' == secondDigit ? ValidationResult.Success : InvalidCpf();
    }

    private static int CalculateCpfDigit(string digits, int length, int initialWeight)
    {
        var sum = 0;
        for (var index = 0; index < length; index++)
            sum += (digits[index] - '0') * (initialWeight - index);

        var digit = (sum * 10) % 11;
        return digit == 10 ? 0 : digit;
    }

    private static ValidationResult InvalidCpf() =>
        new("Informe um CPF válido.", new[] { nameof(Cpf) });
}

public sealed record MemberDto(
    int Id,
    string FirstName,
    string LastName,
    string Phone,
    string? Email,
    string Cpf,
    string DocumentId,
    string Cep,
    string Address,
    string City,
    string State,
    int CongregationId,
    bool Status,
    DateTime CreatedDate,
    string? Congregation);
