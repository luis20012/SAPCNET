using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación de formato para Establishment.
/// name TINYTEXT NOT NULL, street VARCHAR(200) NOT NULL, department + zone obligatorios.
/// </summary>
public static partial class EstablishmentValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 255; // TINYTEXT = 255 bytes
    public const int StreetMinLength = 2;
    public const int StreetMaxLength = 200;

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    public record Result(List<string> Errors, string Nombre, string Street, int? IdDepartment, int? IdZone);

    public static Result Validate(string? nombre, string? street, int? idDepartment, int? idZone)
    {
        var errors = new List<string>();

        nombre = EspaciosRegex().Replace(nombre?.Trim() ?? string.Empty, " ");
        street = EspaciosRegex().Replace(street?.Trim() ?? string.Empty, " ");

        // Nombre
        if (string.IsNullOrEmpty(nombre))
        {
            errors.Add("El nombre es obligatorio.");
        }
        else if (nombre.Length < NombreMinLength || nombre.Length > NombreMaxLength)
        {
            errors.Add($"El nombre debe tener entre {NombreMinLength} y {NombreMaxLength} caracteres.");
        }

        // Dirección (street)
        if (string.IsNullOrEmpty(street))
        {
            errors.Add("La dirección es obligatoria.");
        }
        else if (street.Length < StreetMinLength || street.Length > StreetMaxLength)
        {
            errors.Add($"La dirección debe tener entre {StreetMinLength} y {StreetMaxLength} caracteres.");
        }

        // Departamento
        if (idDepartment is null or 0)
            errors.Add("Debe seleccionar un departamento.");

        // Zona
        if (idZone is null or 0)
            errors.Add("Debe seleccionar una zona.");

        return new Result(errors, nombre, street, idDepartment, idZone);
    }
}
