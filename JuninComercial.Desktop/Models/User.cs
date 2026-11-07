namespace JuninComercial.Desktop.Models;

public class User
{
    public int IdUser { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string? LastName { get; set; }
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public int? IdState { get; set; }

    // Display
    public string StateName { get; set; } = string.Empty;
    public string NombreCompleto => string.IsNullOrEmpty(LastName) ? FirstName : $"{LastName}, {FirstName}";
}
