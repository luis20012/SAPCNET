namespace JuninComercial.Desktop.Models;

/// <summary>
/// Categoría/rubro de un comercio (ej: Gastronomía, Indumentaria, etc.).
/// </summary>
public class Category
{
    public int IdCategory { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
}
