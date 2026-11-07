using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validador reutilizable para tablas catálogo simples (zona, estado, dimensión).
/// Todas comparten la misma regla: un nombre obligatorio, con longitud y formato válidos.
/// </summary>
public static partial class CatalogValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 100;

    // Letras (con acentos), dígitos, espacios y . ' -
    [GeneratedRegex(@"^[\p{L}0-9 .'\-]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    public record Result(List<string> Errors, string Nombre);

    public static Result Validate(string? nombre)
    {
        var errors = new List<string>();

        nombre = EspaciosRegex().Replace(nombre?.Trim() ?? string.Empty, " ");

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
            errors.Add("El nombre solo puede tener letras, números, espacios y los signos . ' - (y al menos una letra).");
        }

        return new Result(errors, nombre);
    }
}
