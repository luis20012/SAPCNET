using JuninComercial.Desktop.Models;

namespace JuninComercial.Desktop.Tests.Models;

/// <summary>
/// Tests de <see cref="Province"/>. Lo único con lógica es PaisDisplay,
/// que es lo que termina viendo el usuario en la columna "País" de la tabla.
/// </summary>
public class ProvinceTests
{
    [Fact]
    public void PaisDisplay_ConNombreDePais_MuestraElNombre()
    {
        var p = new Province { IdCountry = 2, CountryName = "Argentina" };

        Assert.Equal("Argentina", p.PaisDisplay);
    }

    [Fact]
    public void PaisDisplay_SinNombrePeroConId_MuestraElId()
    {
        var p = new Province { IdCountry = 2, CountryName = null };

        Assert.Equal("2", p.PaisDisplay);
    }

    [Fact]
    public void PaisDisplay_SinNombreNiId_DevuelveCadenaVacia()
    {
        var p = new Province { IdCountry = null, CountryName = null };

        Assert.Equal(string.Empty, p.PaisDisplay);
    }

    [Fact]
    public void PaisDisplay_ConNombreYSinId_PrefiereElNombre()
    {
        var p = new Province { IdCountry = null, CountryName = "Argentina" };

        Assert.Equal("Argentina", p.PaisDisplay);
    }

    [Fact]
    public void Province_NuevoTieneNombreVacioNoNulo()
    {
        var p = new Province();

        Assert.Equal(string.Empty, p.Name);
        Assert.Null(p.IdCountry);
        Assert.Null(p.CountryName);
    }
}
