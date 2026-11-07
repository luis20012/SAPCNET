namespace JuninComercial.Desktop.Models;

public class Profile
{
    public int IdProfile { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public bool Status { get; set; } = true;
}
