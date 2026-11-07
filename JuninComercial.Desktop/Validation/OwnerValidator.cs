using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación de formato para Owner.
/// name VARCHAR(45) NOT NULL, phone VARCHAR(45) NOT NULL, email VARCHAR(100) NULL,
/// cuit INT NOT NULL, address VARCHAR(100) NOT NULL.
/// </summary>
public static partial class OwnerValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 45;
    public const int PhoneMaxLength = 45;
    public const int EmailMaxLength = 100;
    public const int AddressMinLength = 2;
    public const int AddressMaxLength = 100;

    [GeneratedRegex(@"^[\p{L}0-9 .'\-,&]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public record Result(List<string> Errors, string Nombre, string Phone, string? Email, int? Cuit, string Address);

    public static Result Validate(string? nombre, string? phone, string? email, string? cuitStr, string? address)
    {
        var errors = new List<string>();

        nombre = EspaciosRegex().Replace(nombre?.Trim() ?? string.Empty, " ");
        phone = phone?.Trim() ?? string.Empty;
        email = email?.Trim();
        if (string.IsNullOrEmpty(email)) email = null;
        cuitStr = cuitStr?.Trim() ?? string.Empty;
        address = EspaciosRegex().Replace(address?.Trim() ?? string.Empty, " ");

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
            errors.Add("El nombre solo puede tener letras, números, espacios y los signos . ' - , &");
        }

        // Teléfono (obligatorio)
        if (string.IsNullOrEmpty(phone))
        {
            errors.Add("El teléfono es obligatorio.");
        }
        else if (phone.Length > PhoneMaxLength)
        {
            errors.Add($"El teléfono no puede superar los {PhoneMaxLength} caracteres.");
        }

        // Email (opcional)
        if (email != null)
        {
            if (email.Length > EmailMaxLength)
                errors.Add($"El email no puede superar los {EmailMaxLength} caracteres.");
            else if (!EmailRegex().IsMatch(email))
                errors.Add("El formato del email no es válido.");
        }

        // CUIT (obligatorio, int en la base)
        int? cuit = null;
        if (string.IsNullOrEmpty(cuitStr))
        {
            errors.Add("El CUIT es obligatorio.");
        }
        else if (!int.TryParse(cuitStr, out var c) || c <= 0)
        {
            errors.Add("El CUIT debe ser un número válido.");
        }
        else
        {
            cuit = c;
        }

        // Dirección (obligatoria)
        if (string.IsNullOrEmpty(address))
        {
            errors.Add("La dirección es obligatoria.");
        }
        else if (address.Length < AddressMinLength || address.Length > AddressMaxLength)
        {
            errors.Add($"La dirección debe tener entre {AddressMinLength} y {AddressMaxLength} caracteres.");
        }

        return new Result(errors, nombre, phone, email, cuit, address);
    }
}
