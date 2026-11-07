using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación de formato para Entrepreneur.
/// name VARCHAR(100) NOT NULL, surname VARCHAR(100) NOT NULL,
/// phone VARCHAR(20) NULL, email VARCHAR(100) NULL, estimated_investment DECIMAL(10,2) NULL.
/// </summary>
public static partial class EntrepreneurValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 100;
    public const int SurnameMinLength = 2;
    public const int SurnameMaxLength = 100;
    public const int PhoneMaxLength = 20;
    public const int EmailMaxLength = 100;

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    [GeneratedRegex(@"^[\p{L} .'\-]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public record Result(List<string> Errors, string Nombre, string Surname, string? Phone, string? Email, decimal? Investment);

    public static Result Validate(string? nombre, string? surname, string? phone, string? email, string? investmentStr)
    {
        var errors = new List<string>();

        nombre = EspaciosRegex().Replace(nombre?.Trim() ?? string.Empty, " ");
        surname = EspaciosRegex().Replace(surname?.Trim() ?? string.Empty, " ");
        phone = phone?.Trim();
        if (string.IsNullOrEmpty(phone)) phone = null;
        email = email?.Trim();
        if (string.IsNullOrEmpty(email)) email = null;
        investmentStr = investmentStr?.Trim();

        // Nombre
        if (string.IsNullOrEmpty(nombre))
        {
            errors.Add("El nombre es obligatorio.");
        }
        else if (nombre.Length < NombreMinLength || nombre.Length > NombreMaxLength)
        {
            errors.Add($"El nombre debe tener entre {NombreMinLength} y {NombreMaxLength} caracteres.");
        }
        else if (!NombreRegex().IsMatch(nombre) || !ContieneLetraRegex().IsMatch(nombre))
        {
            errors.Add("El nombre solo puede tener letras, espacios y los signos . ' -");
        }

        // Apellido
        if (string.IsNullOrEmpty(surname))
        {
            errors.Add("El apellido es obligatorio.");
        }
        else if (surname.Length < SurnameMinLength || surname.Length > SurnameMaxLength)
        {
            errors.Add($"El apellido debe tener entre {SurnameMinLength} y {SurnameMaxLength} caracteres.");
        }
        else if (!NombreRegex().IsMatch(surname) || !ContieneLetraRegex().IsMatch(surname))
        {
            errors.Add("El apellido solo puede tener letras, espacios y los signos . ' -");
        }

        // Teléfono (opcional)
        if (phone != null && phone.Length > PhoneMaxLength)
            errors.Add($"El teléfono no puede superar los {PhoneMaxLength} caracteres.");

        // Email (opcional)
        if (email != null)
        {
            if (email.Length > EmailMaxLength)
                errors.Add($"El email no puede superar los {EmailMaxLength} caracteres.");
            else if (!EmailRegex().IsMatch(email))
                errors.Add("El formato del email no es válido.");
        }

        // Inversión estimada (opcional)
        decimal? investment = null;
        if (!string.IsNullOrEmpty(investmentStr))
        {
            if (!decimal.TryParse(investmentStr, System.Globalization.NumberStyles.AllowDecimalPoint,
                    System.Globalization.CultureInfo.InvariantCulture, out var inv) || inv < 0)
            {
                errors.Add("La inversión estimada debe ser un número positivo.");
            }
            else
            {
                investment = inv;
            }
        }

        return new Result(errors, nombre, surname, phone, email, investment);
    }
}
