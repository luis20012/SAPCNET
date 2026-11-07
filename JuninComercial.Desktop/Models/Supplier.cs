namespace JuninComercial.Desktop.Models;

/// <summary>
/// Proveedor. Tabla supplier: name, cuit, phone.
/// </summary>
public class Supplier
{
    public int IdSupplier { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Cuit { get; set; } = string.Empty;
    public string? Phone { get; set; }
}
