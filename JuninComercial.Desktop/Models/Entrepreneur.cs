namespace JuninComercial.Desktop.Models;

public class Entrepreneur
{
    public int IdEntrepreneur { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Surname { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public decimal? EstimatedInvestment { get; set; }
    public int? IdCategory { get; set; }
    public int? IdUser { get; set; }

    // Display
    public string CategoryName { get; set; } = string.Empty;
    public string NombreCompleto => $"{Surname}, {Name}";
}
