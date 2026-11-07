using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación de formato para Profile.
/// name VARCHAR(50) NOT NULL UNIQUE, description TEXT NULL.
/// </summary>
public static partial class ProfileValidator
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 50;
    public const int DescriptionMaxLength = 5000;

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    public record Result(List<string> Errors, string Name, string? Description);

    public static Result Validate(string? name, string? description)
    {
        var errors = new List<string>();

        name = EspaciosRegex().Replace(name?.Trim() ?? string.Empty, " ");
        description = description?.Trim();
        if (string.IsNullOrEmpty(description)) description = null;

        if (string.IsNullOrEmpty(name))
        {
            errors.Add("El nombre es obligatorio.");
        }
        else if (name.Length < NameMinLength || name.Length > NameMaxLength)
        {
            errors.Add($"El nombre debe tener entre {NameMinLength} y {NameMaxLength} caracteres.");
        }

        if (description != null && description.Length > DescriptionMaxLength)
            errors.Add($"La descripción no puede superar los {DescriptionMaxLength} caracteres.");

        return new Result(errors, name, description);
    }
}
