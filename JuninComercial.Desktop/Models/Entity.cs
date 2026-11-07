namespace JuninComercial.Desktop.Models;

/// <summary>
/// Entidad comercial: el registro principal del directorio.
/// Tabla entity con FK a zone, state, dimension, address y categorías vía entity_category.
/// </summary>
public class Entity
{
    public int IdEntity { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public string? Www { get; set; }
    public string? Link { get; set; }

    // FK ids
    public int IdDimension { get; set; }
    public int IdZone { get; set; }
    public int IdAddress { get; set; }
    public int IdState { get; set; }

    // Display names (vienen de JOINs, no son columnas de entity)
    public string? DimensionName { get; set; }
    public string? ZoneName { get; set; }
    public string? AddressStreet { get; set; }
    public string? StateName { get; set; }
}
