namespace JuninComercial.Desktop.Models;

/// <summary>
/// Estado de una entidad/comercio (Activo, A verificar, etc.).
/// </summary>
public class State
{
    public int IdState { get; set; }
    public string Name { get; set; } = string.Empty;
}
