namespace JuninComercial.Desktop.Models;

public class Comment
{
    public int IdComment { get; set; }
    public string Content { get; set; } = string.Empty;
    public int IdEntity { get; set; }

    // Display
    public string EntityName { get; set; } = string.Empty;
    public string DateCreate { get; set; } = string.Empty;
}
