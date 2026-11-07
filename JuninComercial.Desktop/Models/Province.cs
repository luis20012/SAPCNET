namespace JuninComercial.Desktop.Models;

/// <summary>
/// Equivalente a org.junincomercial.model.Province del proyecto JavaFX original.
/// Nota: en la base, id_country/id_user_create/id_user_update/date_create/dtae_update
/// son VARCHAR(45) (no INT/DATETIME). Se almacenan como string y se parsean al leer.
/// </summary>
public class Province
{
    public int IdProvince { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? IdCountry { get; set; }

    /// <summary>Nombre del país (LEFT JOIN al listar). No es columna de province.</summary>
    public string? CountryName { get; set; }

    /// <summary>Lo que muestra la tabla: el nombre del país, o el ID si no existe.</summary>
    public string PaisDisplay => CountryName ?? IdCountry?.ToString() ?? string.Empty;
}
