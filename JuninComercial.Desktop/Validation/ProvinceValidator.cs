using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Reglas de validación de formato para Province.
/// Límites tomados de la tabla: name VARCHAR(45) NOT NULL, id_country VARCHAR(45) (almacena un int).
/// No valida unicidad ni existencia del país: eso lo resuelve ProvinceRepository.
/// </summary>
public static partial class ProvinceValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 45;

    // Letras (con acentos), espacios y . ' - ("Buenos Aires", "Entre Ríos", "Tierra del Fuego").
    [GeneratedRegex(@"^[\p{L} .'\-]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    /// <param name="Nombre">Nombre normalizado (sin espacios de más), listo para guardar.</param>
    public record Result(List<string> Errors, string Nombre, int? IdCountry);

    /// <param name="idCountry">ID elegido en el desplegable (null si no se eligió ninguno).</param>
    public static Result Validate(string? nombre, int? idCountry)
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
            errors.Add("El nombre solo puede tener letras, espacios y los signos . ' -");
        }

        if (idCountry is null or <= 0)
        {
            errors.Add("Seleccioná un país.");
            idCountry = null;
        }

        return new Result(errors, nombre, idCountry);
    }
}
