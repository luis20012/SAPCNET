using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

/// <summary>
/// Tests de <see cref="ProvinceValidator"/>: reglas de formato puras (sin base de datos ni WPF).
/// </summary>
public class ProvinceValidatorTests
{
    private const int PaisValido = 1;
    private const string NombreValido = "Buenos Aires";

    // ---------------------------------------------------------------- caso feliz

    [Fact]
    public void Validate_ConDatosValidos_NoDevuelveErrores()
    {
        var result = ProvinceValidator.Validate(NombreValido, PaisValido);

        Assert.Empty(result.Errors);
        Assert.Equal("Buenos Aires", result.Nombre);
        Assert.Equal(PaisValido, result.IdCountry);
    }

    [Theory]
    [InlineData("Buenos Aires")]
    [InlineData("Entre Ríos")]             // acento
    [InlineData("Tierra del Fuego")]
    [InlineData("Río Negro")]
    [InlineData("Santiago del Estero")]
    [InlineData("San Luis")]
    [InlineData("O'Higgins")]              // apóstrofo
    [InlineData("Gral. San Martín")]       // punto
    [InlineData("Tierra-Alta")]            // guion
    public void Validate_NombresConFormatoPermitido_NoDevuelveErrores(string nombre)
    {
        var result = ProvinceValidator.Validate(nombre, PaisValido);

        Assert.Empty(result.Errors);
    }

    // ---------------------------------------------------------------- normalización

    [Theory]
    [InlineData("  Buenos Aires  ", "Buenos Aires")]
    [InlineData("Entre   Ríos", "Entre Ríos")]
    [InlineData("\tSanta\n Fe ", "Santa Fe")]
    public void Validate_NormalizaEspaciosDelNombre(string entrada, string esperado)
    {
        var result = ProvinceValidator.Validate(entrada, PaisValido);

        Assert.Empty(result.Errors);
        Assert.Equal(esperado, result.Nombre);
    }

    // ---------------------------------------------------------------- nombre inválido

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Validate_SinNombre_DevuelveErrorDeObligatorio(string? nombre)
    {
        var result = ProvinceValidator.Validate(nombre, PaisValido);

        Assert.Contains("El nombre es obligatorio.", result.Errors);
        Assert.Equal(string.Empty, result.Nombre);
    }

    [Fact]
    public void Validate_NombreDemasiadoCorto_DevuelveErrorDeLongitud()
    {
        var result = ProvinceValidator.Validate("A", PaisValido);

        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 45 caracteres"));
    }

    [Fact]
    public void Validate_NombreDemasiadoLargo_DevuelveErrorDeLongitud()
    {
        var nombre = new string('A', ProvinceValidator.NombreMaxLength + 1);

        var result = ProvinceValidator.Validate(nombre, PaisValido);

        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 45 caracteres"));
    }

    [Theory]
    [InlineData(ProvinceValidator.NombreMinLength)]
    [InlineData(ProvinceValidator.NombreMaxLength)]
    public void Validate_NombreEnElLimiteDeLongitud_EsValido(int largo)
    {
        var nombre = new string('A', largo);

        var result = ProvinceValidator.Validate(nombre, PaisValido);

        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("Buenos Aires!")]
    [InlineData("Buenos@Aires")]
    [InlineData("Buenos_Aires")]
    [InlineData("Buenos/Aires")]
    [InlineData("<script>")]
    [InlineData("123")]              // solo dígitos (no tiene letras)
    public void Validate_NombreConCaracteresNoPermitidos_DevuelveError(string nombre)
    {
        var result = ProvinceValidator.Validate(nombre, PaisValido);

        Assert.Contains(result.Errors, e => e.Contains("solo puede tener letras"));
    }

    // ---------------------------------------------------------------- país inválido

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_SinPaisValido_DevuelveErrorYNormalizaANull(int? idCountry)
    {
        var result = ProvinceValidator.Validate(NombreValido, idCountry);

        Assert.Contains("Seleccioná un país.", result.Errors);
        Assert.Null(result.IdCountry);
    }

    // ---------------------------------------------------------------- errores combinados

    [Fact]
    public void Validate_ConTodosLosCamposInvalidos_AcumulaLosDosErrores()
    {
        var result = ProvinceValidator.Validate(null, null);

        Assert.Equal(2, result.Errors.Count);
        Assert.Contains("El nombre es obligatorio.", result.Errors);
        Assert.Contains("Seleccioná un país.", result.Errors);
    }

    [Fact]
    public void Validate_NombreInvalido_ReportaUnSoloErrorDeNombre()
    {
        var result = ProvinceValidator.Validate("!", PaisValido);

        Assert.Single(result.Errors);
    }
}
