namespace JuninComercial.Desktop.Models;

/// <summary>Tabla de unión user_profile (PK compuesta: id_user + id_profile).</summary>
public class UserProfile
{
    public int IdUser { get; set; }
    public int IdProfile { get; set; }

    // Display
    public string UserName { get; set; } = string.Empty;
    public string ProfileName { get; set; } = string.Empty;
}
