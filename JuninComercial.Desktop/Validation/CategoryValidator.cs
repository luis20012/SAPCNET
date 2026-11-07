using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Reglas de validación de formato para Category.
/// name VARCHAR(45) NOT NULL, type VARCHAR(50) NOT NULL.
/// </summary>
public static partial class CategoryValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 45;
    public const int TipoMinLength = 2;
    public const int TipoMaxLength = 50;

    [GeneratedRegex(@"^[\p{L}0-9 .'\-]+$")]
    private static partial Regex TextoRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    public record Result(List<string> Errors, string Nombre, string Tipo);

    public static Result Validate(string? nombre, string? tipo)
    {
        var errors = new List<string>();

        nombre = EspaciosRegex().Replace(nombre?.Trim() ?? string.Empty, " ");
        tipo = EspaciosRegex().Replace(tipo?.Trim() ?? string.Empty, " ");

        if (string.IsNullOrEmpty(nombre))
        {
            errors.Add("El nombre es obligatorio.");
        }
        else if (nombre.Length < NombreMinLength || nombre.Length > NombreMaxLength)
        {
            errors.Add($"El nombre debe tener entre {NombreMinLength} y {NombreMaxLength} caracteres.");
        }
        else if (!TextoRegex().IsMatch(nombre) || !ContieneLetraRegex().IsMatch(nombre))
        {
            errors.Add("El nombre solo puede tener letras, números, espacios y los signos . ' -");
        }

        if (string.IsNullOrEmpty(tipo))
        {
            errors.Add("El tipo es obligatorio.");
        }
        else if (tipo.Length < TipoMinLength || tipo.Length > TipoMaxLength)
        {
            errors.Add($"El tipo debe tener entre {TipoMinLength} y {TipoMaxLength} caracteres.");
        }
        else if (!TextoRegex().IsMatch(tipo) || !ContieneLetraRegex().IsMatch(tipo))
        {
            errors.Add("El tipo solo puede tener letras, números, espacios y los signos . ' -");
        }

        return new Result(errors, nombre, tipo);
    }
}
