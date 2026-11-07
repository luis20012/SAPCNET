using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación de formato para Login.
/// name VARCHAR(50) NOT NULL, password VARCHAR(65) NOT NULL, user_type VARCHAR(50) NOT NULL.
/// </summary>
public static partial class LoginValidator
{
    public const int NameMinLength = 2;
    public const int NameMaxLength = 50;
    public const int PasswordMinLength = 4;
    public const int PasswordMaxLength = 65;
    public const int UserTypeMaxLength = 50;

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    public record Result(List<string> Errors, string Name, string Password, string UserType);

    public static Result Validate(string? name, string? password, string? userType)
    {
        var errors = new List<string>();

        name = name?.Trim() ?? string.Empty;
        password = password ?? string.Empty;
        userType = EspaciosRegex().Replace(userType?.Trim() ?? string.Empty, " ");

        // Username
        if (string.IsNullOrEmpty(name))
        {
            errors.Add("El nombre de usuario es obligatorio.");
        }
        else if (name.Length < NameMinLength || name.Length > NameMaxLength)
        {
            errors.Add($"El nombre de usuario debe tener entre {NameMinLength} y {NameMaxLength} caracteres.");
        }

        // Contraseña
        if (string.IsNullOrEmpty(password))
        {
            errors.Add("La contraseña es obligatoria.");
        }
        else if (password.Length < PasswordMinLength || password.Length > PasswordMaxLength)
        {
            errors.Add($"La contraseña debe tener entre {PasswordMinLength} y {PasswordMaxLength} caracteres.");
        }

        // Tipo de usuario
        if (string.IsNullOrEmpty(userType))
        {
            errors.Add("El tipo de usuario es obligatorio.");
        }
        else if (userType.Length > UserTypeMaxLength)
        {
            errors.Add($"El tipo de usuario no puede superar los {UserTypeMaxLength} caracteres.");
        }

        return new Result(errors, name, password, userType);
    }
}
