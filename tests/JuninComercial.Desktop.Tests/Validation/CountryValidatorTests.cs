using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

/// <summary>
/// Tests de <see cref="CountryValidator"/>: reglas de formato puras (sin base de datos ni WPF).
/// Sigue el mismo patrón que DepartmentValidatorTests.
/// </summary>
public class CountryValidatorTests
{
    private const string NombreValido = "Argentina";
    private const string CodigoValido = "AR";

    // ---------------------------------------------------------------- caso feliz

    [Fact]
    public void Validate_ConDatosValidos_NoDevuelveErrores()
    {
        var result = CountryValidator.Validate(NombreValido, CodigoValido);

        Assert.Empty(result.Errors);
        Assert.Equal("Argentina", result.Nombre);
        Assert.Equal("AR", result.Codigo);
    }

    [Theory]
    [InlineData("Argentina")]
    [InlineData("Costa de Marfil")]       // espacios
    [InlineData("Guinea-Bisáu")]          // guion + acento
    [InlineData("St. Lucia")]             // punto
    [InlineData("Côte d'Ivoire")]         // apóstrofo + acento
    [InlineData("São Tomé")]              // caracteres unicode
    public void Validate_NombresConFormatoPermitido_NoDevuelveErrores(string nombre)
    {
        var result = CountryValidator.Validate(nombre, CodigoValido);

        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("AR")]
    [InlineData("ARG")]
    [InlineData("ARGENTINA")]
    public void Validate_CodigosConFormatoPermitido_NoDevuelveErrores(string codigo)
    {
        var result = CountryValidator.Validate(NombreValido, codigo);

        Assert.Empty(result.Errors);
    }

    // ---------------------------------------------------------------- normalización

    [Theory]
    [InlineData("  Argentina  ", "Argentina")]                   // recorta extremos
    [InlineData("Costa   de   Marfil", "Costa de Marfil")]       // colapsa espacios internos
    [InlineData("\tSan\n Marino ", "San Marino")]                 // tabs y saltos de línea
    public void Validate_NormalizaEspaciosDelNombre(string entrada, string esperado)
    {
        var result = CountryValidator.Validate(entrada, CodigoValido);

        Assert.Empty(result.Errors);
        Assert.Equal(esperado, result.Nombre);
    }

    [Theory]
    [InlineData("ar", "AR")]           // minúsculas → mayúsculas
    [InlineData("  ar  ", "AR")]       // recorta + convierte
    [InlineData("Arg", "ARG")]
    public void Validate_NormalizaCodigoAMayusculas(string entrada, string esperado)
    {
        var result = CountryValidator.Validate(NombreValido, entrada);

        Assert.Empty(result.Errors);
        Assert.Equal(esperado, result.Codigo);
    }

    // ---------------------------------------------------------------- nombre inválido

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData("\t\n")]
    public void Validate_SinNombre_DevuelveErrorDeObligatorio(string? nombre)
    {
        var result = CountryValidator.Validate(nombre, CodigoValido);

        Assert.Contains("El nombre es obligatorio.", result.Errors);
    }

    [Fact]
    public void Validate_NombreDemasiadoCorto_DevuelveErrorDeLongitud()
    {
        var result = CountryValidator.Validate("A", CodigoValido);

        Assert.Contains(result.Errors, e => e.Contains($"entre {CountryValidator.NombreMinLength} y {CountryValidator.NombreMaxLength}"));
    }

    [Fact]
    public void Validate_NombreDemasiadoLargo_DevuelveErrorDeLongitud()
    {
        var nombre = new string('A', CountryValidator.NombreMaxLength + 1);

        var result = CountryValidator.Validate(nombre, CodigoValido);

        Assert.Contains(result.Errors, e => e.Contains($"entre {CountryValidator.NombreMinLength} y {CountryValidator.NombreMaxLength}"));
    }

    [Theory]
    [InlineData(CountryValidator.NombreMinLength)]    // 2: límite inferior exacto
    [InlineData(CountryValidator.NombreMaxLength)]    // 100: límite superior exacto
    public void Validate_NombreEnElLimiteDeLongitud_EsValido(int largo)
    {
        var nombre = new string('A', largo);

        var result = CountryValidator.Validate(nombre, CodigoValido);

        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("Argentina!")]       // signo no permitido
    [InlineData("Argentina@2024")]
    [InlineData("Argentina_Norte")]  // guion bajo
    [InlineData("Argentina/Sur")]
    [InlineData("<script>")]
    [InlineData("123")]              // solo números: no contiene letras (y tiene dígitos)
    public void Validate_NombreConCaracteresNoPermitidos_DevuelveError(string nombre)
    {
        var result = CountryValidator.Validate(nombre, CodigoValido);

        Assert.Contains(result.Errors, e => e.Contains("solo puede tener letras"));
    }

    // ---------------------------------------------------------------- código inválido

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_SinCodigo_DevuelveErrorDeObligatorio(string? codigo)
    {
        var result = CountryValidator.Validate(NombreValido, codigo);

        Assert.Contains("El código es obligatorio.", result.Errors);
    }

    [Theory]
    [InlineData("A")]             // 1 letra: muy corto
    [InlineData("ABCDEFGHIJK")]   // 11 letras: muy largo
    [InlineData("A1")]            // contiene dígito
    [InlineData("A-B")]           // contiene guion
    [InlineData("A B")]           // contiene espacio
    [InlineData("12")]            // solo dígitos
    public void Validate_CodigoConFormatoInvalido_DevuelveError(string codigo)
    {
        var result = CountryValidator.Validate(NombreValido, codigo);

        Assert.Contains(result.Errors, e => e.Contains("letras") && e.Contains("sin números"));
    }

    [Theory]
    [InlineData(CountryValidator.CodigoMinLength)]    // 2: límite inferior exacto
    [InlineData(CountryValidator.CodigoMaxLength)]    // 10: límite superior exacto
    public void Validate_CodigoEnElLimiteDeLongitud_EsValido(int largo)
    {
        var codigo = new string('A', largo);

        var result = CountryValidator.Validate(NombreValido, codigo);

        Assert.Empty(result.Errors);
    }

    // ---------------------------------------------------------------- errores combinados

    [Fact]
    public void Validate_ConAmbosInvalidos_AcumulaLosDosErrores()
    {
        var result = CountryValidator.Validate(null, null);

        Assert.Equal(2, result.Errors.Count);
        Assert.Contains("El nombre es obligatorio.", result.Errors);
        Assert.Contains("El código es obligatorio.", result.Errors);
    }

    [Fact]
    public void Validate_NombreInvalido_ReportaUnSoloErrorDeNombre()
    {
        // Las reglas de nombre son excluyentes (if / else if): nunca se apilan dos.
        var result = CountryValidator.Validate("!", CodigoValido);

        Assert.Single(result.Errors);
    }

    [Fact]
    public void Validate_CodigoInvalido_ReportaUnSoloErrorDeCodigo()
    {
        var result = CountryValidator.Validate(NombreValido, "1");

        Assert.Single(result.Errors);
    }
}
