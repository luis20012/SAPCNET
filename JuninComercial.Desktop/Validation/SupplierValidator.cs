using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación de formato para Supplier.
/// name VARCHAR(45) NOT NULL, cuit VARCHAR(15) NOT NULL, phone VARCHAR(45) NULL.
/// </summary>
public static partial class SupplierValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 45;
    public const int CuitLength = 11;
    public const int PhoneMaxLength = 45;

    [GeneratedRegex(@"^[\p{L}0-9 .'\-,&]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    // CUIT argentino: 11 dígitos (ej: 20-12345678-9 → se guarda sin guiones)
    [GeneratedRegex(@"^\d{11}$")]
    private static partial Regex CuitRegex();

    public record Result(List<string> Errors, string Nombre, string Cuit, string? Phone);

    public static Result Validate(string? nombre, string? cuit, string? phone)
    {
        var errors = new List<string>();

        nombre = EspaciosRegex().Replace(nombre?.Trim() ?? string.Empty, " ");
        cuit = cuit?.Trim().Replace("-", "") ?? string.Empty;
        phone = phone?.Trim();
        if (string.IsNullOrEmpty(phone)) phone = null;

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

        if (string.IsNullOrEmpty(cuit))
        {
            errors.Add("El CUIT es obligatorio.");
        }
        else if (!CuitRegex().IsMatch(cuit))
        {
            errors.Add($"El CUIT debe tener {CuitLength} dígitos (sin guiones).");
        }

        if (phone != null && phone.Length > PhoneMaxLength)
        {
            errors.Add($"El teléfono no puede superar los {PhoneMaxLength} caracteres.");
        }

        return new Result(errors, nombre, cuit, phone);
    }
}
