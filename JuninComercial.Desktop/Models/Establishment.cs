namespace JuninComercial.Desktop.Models;

public class Establishment
{
    public int IdEstablishment { get; set; }
    public string Name { get; set; } = string.Empty;
    public int IdDepartment { get; set; }
    public int IdAddress { get; set; }
    public int IdZone { get; set; }

    // Display helpers (vienen de JOINs)
    public string DepartmentName { get; set; } = string.Empty;
    public string ZoneName { get; set; } = string.Empty;
    public string Street { get; set; } = string.Empty;

    public string DepartamentoDisplay => IdDepartment > 0 ? $"{DepartmentName} (#{IdDepartment})" : "(sin departamento)";
    public string ZonaDisplay => IdZone > 0 ? $"{ZoneName} (#{IdZone})" : "(sin zona)";
}
