using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

/// <summary>
/// Tests de <see cref="CategoryValidator"/>.
/// </summary>
public class CategoryValidatorTests
{
    [Fact]
    public void Validate_ConDatosValidos_NoDevuelveErrores()
    {
        var result = CategoryValidator.Validate("Gastronomía", "Comercio");
        Assert.Empty(result.Errors);
        Assert.Equal("Gastronomía", result.Nombre);
        Assert.Equal("Comercio", result.Tipo);
    }

    [Theory]
    [InlineData(null, "Tipo")]
    [InlineData("", "Tipo")]
    [InlineData("   ", "Tipo")]
    public void Validate_SinNombre_DevuelveError(string? nombre, string tipo)
    {
        var result = CategoryValidator.Validate(nombre, tipo);
        Assert.Contains("El nombre es obligatorio.", result.Errors);
    }

    [Theory]
    [InlineData("Nombre", null)]
    [InlineData("Nombre", "")]
    [InlineData("Nombre", "   ")]
    public void Validate_SinTipo_DevuelveError(string nombre, string? tipo)
    {
        var result = CategoryValidator.Validate(nombre, tipo);
        Assert.Contains("El tipo es obligatorio.", result.Errors);
    }

    [Fact]
    public void Validate_AmbosVacios_AcumulaDosErrores()
    {
        var result = CategoryValidator.Validate(null, null);
        Assert.Equal(2, result.Errors.Count);
    }

    [Fact]
    public void Validate_NombreDemasiadoLargo_DevuelveError()
    {
        var result = CategoryValidator.Validate(new string('A', 46), "Tipo");
        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 45"));
    }

    [Fact]
    public void Validate_TipoDemasiadoLargo_DevuelveError()
    {
        var result = CategoryValidator.Validate("Nombre", new string('A', 51));
        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 50"));
    }

    [Theory]
    [InlineData("  Gastronomía  ", "  Comercio  ", "Gastronomía", "Comercio")]
    public void Validate_NormalizaEspacios(string nombre, string tipo, string nomEsperado, string tipoEsperado)
    {
        var result = CategoryValidator.Validate(nombre, tipo);
        Assert.Empty(result.Errors);
        Assert.Equal(nomEsperado, result.Nombre);
        Assert.Equal(tipoEsperado, result.Tipo);
    }
}
