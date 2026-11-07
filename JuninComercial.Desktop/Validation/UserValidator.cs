using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación de formato para User.
/// first_name VARCHAR(100) NOT NULL, last_name VARCHAR(100) NULL,
/// email VARCHAR(150) NOT NULL UNIQUE, phone VARCHAR(30) NULL.
/// </summary>
public static partial class UserValidator
{
    public const int FirstNameMinLength = 2;
    public const int FirstNameMaxLength = 100;
    public const int LastNameMaxLength = 100;
    public const int EmailMaxLength = 150;
    public const int PhoneMaxLength = 30;

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    [GeneratedRegex(@"^[\p{L} .'\-]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public record Result(List<string> Errors, string FirstName, string? LastName, string Email, string? Phone);

    public static Result Validate(string? firstName, string? lastName, string? email, string? phone)
    {
        var errors = new List<string>();

        firstName = EspaciosRegex().Replace(firstName?.Trim() ?? string.Empty, " ");
        lastName = lastName?.Trim();
        if (string.IsNullOrEmpty(lastName)) lastName = null;
        else lastName = EspaciosRegex().Replace(lastName, " ");
        email = email?.Trim() ?? string.Empty;
        phone = phone?.Trim();
        if (string.IsNullOrEmpty(phone)) phone = null;

        // Nombre
        if (string.IsNullOrEmpty(firstName))
        {
            errors.Add("El nombre es obligatorio.");
        }
        else if (firstName.Length < FirstNameMinLength || firstName.Length > FirstNameMaxLength)
        {
            errors.Add($"El nombre debe tener entre {FirstNameMinLength} y {FirstNameMaxLength} caracteres.");
        }
        else if (!NombreRegex().IsMatch(firstName) || !ContieneLetraRegex().IsMatch(firstName))
        {
            errors.Add("El nombre solo puede tener letras, espacios y los signos . ' -");
        }

        // Apellido (opcional)
        if (lastName != null)
        {
            if (lastName.Length > LastNameMaxLength)
                errors.Add($"El apellido no puede superar los {LastNameMaxLength} caracteres.");
            else if (!NombreRegex().IsMatch(lastName) || !ContieneLetraRegex().IsMatch(lastName))
                errors.Add("El apellido solo puede tener letras, espacios y los signos . ' -");
        }

        // Email (obligatorio)
        if (string.IsNullOrEmpty(email))
        {
            errors.Add("El email es obligatorio.");
        }
        else if (email.Length > EmailMaxLength)
        {
            errors.Add($"El email no puede superar los {EmailMaxLength} caracteres.");
        }
        else if (!EmailRegex().IsMatch(email))
        {
            errors.Add("El formato del email no es válido.");
        }

        // Teléfono (opcional)
        if (phone != null && phone.Length > PhoneMaxLength)
            errors.Add($"El teléfono no puede superar los {PhoneMaxLength} caracteres.");

        return new Result(errors, firstName, lastName, email, phone);
    }
}
