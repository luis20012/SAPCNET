namespace JuninComercial.Desktop.Models;

public class Login
{
    public int IdLogin { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public string UserType { get; set; } = string.Empty;
    public double Latitude { get; set; }
    public double Longitude { get; set; }
}
