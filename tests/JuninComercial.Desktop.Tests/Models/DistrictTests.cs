using JuninComercial.Desktop.Models;

namespace JuninComercial.Desktop.Tests.Models;

/// <summary>
/// Tests de <see cref="District"/>. Lo único con lógica es DepartamentoDisplay.
/// </summary>
public class DistrictTests
{
    [Fact]
    public void DepartamentoDisplay_ConNombreDeDepartamento_MuestraElNombre()
    {
        var d = new District { IdDepartment = 10, DepartmentName = "Junín" };

        Assert.Equal("Junín", d.DepartamentoDisplay);
    }

    [Fact]
    public void DepartamentoDisplay_SinNombrePeroConId_MuestraElId()
    {
        var d = new District { IdDepartment = 10, DepartmentName = null };

        Assert.Equal("10", d.DepartamentoDisplay);
    }

    [Fact]
    public void DepartamentoDisplay_SinNombreNiId_DevuelveCadenaVacia()
    {
        var d = new District { IdDepartment = null, DepartmentName = null };

        Assert.Equal(string.Empty, d.DepartamentoDisplay);
    }

    [Fact]
    public void DepartamentoDisplay_ConNombreYSinId_PrefiereElNombre()
    {
        var d = new District { IdDepartment = null, DepartmentName = "Junín" };

        Assert.Equal("Junín", d.DepartamentoDisplay);
    }

    [Fact]
    public void District_NuevoTieneNombreVacioNoNulo()
    {
        var d = new District();

        Assert.Equal(string.Empty, d.Name);
        Assert.Null(d.IdDepartment);
        Assert.Null(d.DepartmentName);
    }
}
