namespace JuninComercial.Desktop.Models;

/// <summary>
/// Propietario de comercio. Tabla owner: name, phone, email, cuit, address.
/// Nota: date_create y date_update son INT en la base (diseño legacy).
/// </summary>
public class Owner
{
    public int IdOwner { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Phone { get; set; } = string.Empty;
    public string? Email { get; set; }
    public int Cuit { get; set; }
    public string Address { get; set; } = string.Empty;
}
