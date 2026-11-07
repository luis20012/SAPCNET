namespace JuninComercial.Desktop.Models;

/// <summary>
/// Distrito, nivel más bajo de la jerarquía geográfica:
/// country → province → department → district.
/// </summary>
public class District
{
    public int IdDistrict { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? IdDepartment { get; set; }
    public int? IdUserCreate { get; set; }
    public int? IdUserUpdate { get; set; }
    public DateTime? DateCreate { get; set; }
    public DateTime? DateUpdate { get; set; }

    /// <summary>Nombre del departamento (LEFT JOIN al listar). No es columna de district.</summary>
    public string? DepartmentName { get; set; }

    /// <summary>Lo que muestra la tabla: el nombre del departamento, o el ID si no existe.</summary>
    public string DepartamentoDisplay => DepartmentName ?? IdDepartment?.ToString() ?? string.Empty;
}
