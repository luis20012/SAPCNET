using System.Text.RegularExpressions;

namespace JuninComercial.Desktop.Validation;

/// <summary>
/// Validación para Comment. content TEXT NOT NULL, id_entity obligatorio.
/// </summary>
public static partial class CommentValidator
{
    public const int ContentMinLength = 2;
    public const int ContentMaxLength = 5000;

    [GeneratedRegex(@"\s+")]
    private static partial Regex EspaciosRegex();

    public record Result(List<string> Errors, string Content, int? IdEntity);

    public static Result Validate(string? content, int? idEntity)
    {
        var errors = new List<string>();

        content = EspaciosRegex().Replace(content?.Trim() ?? string.Empty, " ");

        if (string.IsNullOrEmpty(content))
        {
            errors.Add("El comentario es obligatorio.");
        }
        else if (content.Length < ContentMinLength || content.Length > ContentMaxLength)
        {
            errors.Add($"El comentario debe tener entre {ContentMinLength} y {ContentMaxLength} caracteres.");
        }

        if (idEntity is null or 0)
            errors.Add("Debe seleccionar una entidad.");

        return new Result(errors, content, idEntity);
    }
}
