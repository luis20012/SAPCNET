using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Reglas de validación de formato para Entity (comercio/entidad).
/// name VARCHAR(100) NOT NULL, description VARCHAR(150), phone VARCHAR(50),
/// email VARCHAR(45), www VARCHAR(70), link VARCHAR(70), street (address) VARCHAR(200).
/// Las FK (dimension, zone, state) son obligatorias en la tabla.
/// </summary>
public static partial class EntityValidator
{
    public const int NombreMinLength = 2;
    public const int NombreMaxLength = 100;
    public const int DescripcionMaxLength = 150;
    public const int TelefonoMaxLength = 50;
    public const int EmailMaxLength = 45;
    public const int WwwMaxLength = 70;
    public const int DireccionMinLength = 2;
    public const int DireccionMaxLength = 200;

    [GeneratedRegex(@"^[\p{L}0-9 .'\-,&]+$")]
    private static partial Regex NombreRegex();

    [GeneratedRegex(@"\p{L}")]
    private static partial Regex ContieneLetraRegex();

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    [GeneratedRegex(@"^[^@\s]+@[^@\s]+\.[^@\s]+$")]
    private static partial Regex EmailRegex();

    public record Result(
        List<string> Errors,
        string Nombre,
        string? Descripcion,
        string? Telefono,
        string? Email,
        string? Www,
        string? Link,
        string Direccion,
        int? IdDimension,
        int? IdZone,
        int? IdState);

    public static Result Validate(
        string? nombre, string? descripcion, string? telefono,
        string? email, string? www, string? link,
        string? direccion,
        int? idDimension, int? idZone, int? idState)
    {
        var errors = new List<string>();

        nombre = EspaciosRegex().Replace(nombre?.Trim() ?? string.Empty, " ");
        descripcion = descripcion?.Trim();
        telefono = telefono?.Trim();
        email = email?.Trim();
        www = www?.Trim();
        link = link?.Trim();
        direccion = EspaciosRegex().Replace(direccion?.Trim() ?? string.Empty, " ");

        // Convertir vacíos a null para los opcionales
        if (string.IsNullOrEmpty(descripcion)) descripcion = null;
        if (string.IsNullOrEmpty(telefono)) telefono = null;
        if (string.IsNullOrEmpty(email)) email = null;
        if (string.IsNullOrEmpty(www)) www = null;
        if (string.IsNullOrEmpty(link)) link = null;

        // --- Nombre (obligatorio)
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

        // --- Descripción (opcional, máximo 150)
        if (descripcion != null && descripcion.Length > DescripcionMaxLength)
        {
            errors.Add($"La descripción no puede superar los {DescripcionMaxLength} caracteres.");
        }

        // --- Teléfono (opcional, máximo 50)
        if (telefono != null && telefono.Length > TelefonoMaxLength)
        {
            errors.Add($"El teléfono no puede superar los {TelefonoMaxLength} caracteres.");
        }

        // --- Email (opcional, formato básico)
        if (email != null)
        {
            if (email.Length > EmailMaxLength)
                errors.Add($"El email no puede superar los {EmailMaxLength} caracteres.");
            else if (!EmailRegex().IsMatch(email))
                errors.Add("El formato del email no es válido.");
        }

        // --- Www (opcional, máximo 70)
        if (www != null && www.Length > WwwMaxLength)
        {
            errors.Add($"El sitio web no puede superar los {WwwMaxLength} caracteres.");
        }

        // --- Dirección (obligatoria)
        if (string.IsNullOrEmpty(direccion))
        {
            errors.Add("La dirección es obligatoria.");
        }
        else if (direccion.Length < DireccionMinLength || direccion.Length > DireccionMaxLength)
        {
            errors.Add($"La dirección debe tener entre {DireccionMinLength} y {DireccionMaxLength} caracteres.");
        }

        // --- FK obligatorias
        if (idDimension is null or <= 0)
        {
            errors.Add("Seleccioná una dimensión.");
            idDimension = null;
        }

        if (idZone is null or <= 0)
        {
            errors.Add("Seleccioná una zona.");
            idZone = null;
        }

        if (idState is null or <= 0)
        {
            errors.Add("Seleccioná un estado.");
            idState = null;
        }

        return new Result(errors, nombre, descripcion, telefono, email, www, link,
            direccion, idDimension, idZone, idState);
    }
}
