using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Reglas de validación de formato para District.
/// Límites tomados de la tabla: name VARCHAR(100) NULL, id_department INT NULL.
/// No valida unicidad ni existencia del departamento: eso lo resuelve DistrictRepository.
/// </summary>
public static partial class DistrictValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 100;

    // Letras (con acentos), dígitos ("Barrio 9 de Julio"), espacios y . ' -
    [GeneratedRegex(@"^[\p{L}0-9 .'\-]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    /// <param name="Nombre">Nombre normalizado (sin espacios de más), listo para guardar.</param>
    public record Result(List<string> Errors, string Nombre, int? IdDepartment);

    /// <param name="idDepartment">ID elegido en el desplegable (null si no se eligió ninguno).</param>
    public static Result Validate(string? nombre, int? idDepartment)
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

        if (idDepartment is null or <= 0)
        {
            errors.Add("Seleccioná un departamento.");
            idDepartment = null;
        }

        return new Result(errors, nombre, idDepartment);
    }
}
