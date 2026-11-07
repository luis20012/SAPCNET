using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

/// <summary>
/// Tests del validador reutilizable para catálogos simples (zona, estado, dimensión).
/// </summary>
public class CatalogValidatorTests
{
    [Fact]
    public void Validate_ConNombreValido_NoDevuelveErrores()
    {
        var result = CatalogValidator.Validate("Ciudad");
        Assert.Empty(result.Errors);
        Assert.Equal("Ciudad", result.Nombre);
    }

    [Theory]
    [InlineData("Ciudad")]
    [InlineData("La Colonia")]
    [InlineData("Barrio 9 de Julio")]
    [InlineData("O'Brien")]
    [InlineData("Gral. Alvear")]
    [InlineData("Villa-Dolores")]
    public void Validate_NombresPermitidos_NoDevuelveErrores(string nombre)
    {
        var result = CatalogValidator.Validate(nombre);
        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("  Ciudad  ", "Ciudad")]
    [InlineData("La   Colonia", "La Colonia")]
    public void Validate_NormalizaEspacios(string entrada, string esperado)
    {
        var result = CatalogValidator.Validate(entrada);
        Assert.Empty(result.Errors);
        Assert.Equal(esperado, result.Nombre);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_SinNombre_DevuelveErrorDeObligatorio(string? nombre)
    {
        var result = CatalogValidator.Validate(nombre);
        Assert.Contains("El nombre es obligatorio.", result.Errors);
    }

    [Fact]
    public void Validate_NombreDemasiadoCorto_DevuelveError()
    {
        var result = CatalogValidator.Validate("A");
        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 100"));
    }

    [Fact]
    public void Validate_NombreDemasiadoLargo_DevuelveError()
    {
        var result = CatalogValidator.Validate(new string('A', 101));
        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 100"));
    }

    [Theory]
    [InlineData("Ciudad!")]
    [InlineData("<script>")]
    [InlineData("1234")]
    public void Validate_NombreInvalido_DevuelveError(string nombre)
    {
        var result = CatalogValidator.Validate(nombre);
        Assert.NotEmpty(result.Errors);
    }
}
