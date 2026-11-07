using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

/// <summary>
/// Tests de <see cref="DistrictValidator"/>: reglas de formato puras (sin base de datos ni WPF).
/// </summary>
public class DistrictValidatorTests
{
    private const int DepartamentoValido = 1;
    private const string NombreValido = "Los Nogales";

    // ---------------------------------------------------------------- caso feliz

    [Fact]
    public void Validate_ConDatosValidos_NoDevuelveErrores()
    {
        var result = DistrictValidator.Validate(NombreValido, DepartamentoValido);

        Assert.Empty(result.Errors);
        Assert.Equal("Los Nogales", result.Nombre);
        Assert.Equal(DepartamentoValido, result.IdDepartment);
    }

    [Theory]
    [InlineData("Los Nogales")]
    [InlineData("Barrio 9 de Julio")]      // dígitos
    [InlineData("San Martín")]              // acento
    [InlineData("O'Brien")]                 // apóstrofo
    [InlineData("Gral. Alvear")]            // punto
    [InlineData("Villa-Dolores")]           // guion
    public void Validate_NombresConFormatoPermitido_NoDevuelveErrores(string nombre)
    {
        var result = DistrictValidator.Validate(nombre, DepartamentoValido);

        Assert.Empty(result.Errors);
    }

    // ---------------------------------------------------------------- normalización

    [Theory]
    [InlineData("  Los Nogales  ", "Los Nogales")]
    [InlineData("Barrio   9   de   Julio", "Barrio 9 de Julio")]
    [InlineData("\tSan\n Martín ", "San Martín")]
    public void Validate_NormalizaEspaciosDelNombre(string entrada, string esperado)
    {
        var result = DistrictValidator.Validate(entrada, DepartamentoValido);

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
        var result = DistrictValidator.Validate(nombre, DepartamentoValido);

        Assert.Contains("El nombre es obligatorio.", result.Errors);
        Assert.Equal(string.Empty, result.Nombre);
    }

    [Fact]
    public void Validate_NombreDemasiadoCorto_DevuelveErrorDeLongitud()
    {
        var result = DistrictValidator.Validate("A", DepartamentoValido);

        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 100 caracteres"));
    }

    [Fact]
    public void Validate_NombreDemasiadoLargo_DevuelveErrorDeLongitud()
    {
        var nombre = new string('A', DistrictValidator.NombreMaxLength + 1);

        var result = DistrictValidator.Validate(nombre, DepartamentoValido);

        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 100 caracteres"));
    }

    [Theory]
    [InlineData(DistrictValidator.NombreMinLength)]
    [InlineData(DistrictValidator.NombreMaxLength)]
    public void Validate_NombreEnElLimiteDeLongitud_EsValido(int largo)
    {
        var nombre = new string('A', largo);

        var result = DistrictValidator.Validate(nombre, DepartamentoValido);

        Assert.Empty(result.Errors);
    }

    [Theory]
    [InlineData("Nogales!")]
    [InlineData("Nogales@2024")]
    [InlineData("Nogales_Norte")]
    [InlineData("Nogales/Sur")]
    [InlineData("<script>")]
    [InlineData("1234")]               // solo dígitos
    public void Validate_NombreConCaracteresNoPermitidos_DevuelveError(string nombre)
    {
        var result = DistrictValidator.Validate(nombre, DepartamentoValido);

        Assert.Contains(result.Errors, e => e.Contains("solo puede tener letras"));
    }

    // ---------------------------------------------------------------- departamento inválido

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_SinDepartamentoValido_DevuelveErrorYNormalizaANull(int? idDepartment)
    {
        var result = DistrictValidator.Validate(NombreValido, idDepartment);

        Assert.Contains("Seleccioná un departamento.", result.Errors);
        Assert.Null(result.IdDepartment);
    }

    // ---------------------------------------------------------------- errores combinados

    [Fact]
    public void Validate_ConTodosLosCamposInvalidos_AcumulaLosDosErrores()
    {
        var result = DistrictValidator.Validate(null, null);

        Assert.Equal(2, result.Errors.Count);
        Assert.Contains("El nombre es obligatorio.", result.Errors);
        Assert.Contains("Seleccioná un departamento.", result.Errors);
    }

    [Fact]
    public void Validate_NombreInvalido_ReportaUnSoloErrorDeNombre()
    {
        var result = DistrictValidator.Validate("!", DepartamentoValido);

        Assert.Single(result.Errors);
    }
}
