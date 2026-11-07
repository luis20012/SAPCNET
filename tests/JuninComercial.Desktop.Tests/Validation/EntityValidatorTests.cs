using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

/// <summary>
/// Tests de <see cref="EntityValidator"/>: reglas de formato puras (sin base de datos ni WPF).
/// </summary>
public class EntityValidatorTests
{
    private const string NombreValido = "Panadería San Martín";
    private const string DireccionValida = "Av. San Martín 1234";
    private const int DimValida = 1;
    private const int ZonaValida = 1;
    private const int EstadoValido = 1;

    private static EntityValidator.Result ValidarCompleto(
        string? nombre = null, string? descripcion = null, string? telefono = null,
        string? email = null, string? www = null, string? link = null,
        string? direccion = null, int? dim = null, int? zona = null, int? estado = null)
    {
        return EntityValidator.Validate(
            nombre ?? NombreValido, descripcion, telefono,
            email, www, link,
            direccion ?? DireccionValida,
            dim ?? DimValida, zona ?? ZonaValida, estado ?? EstadoValido);
    }

    // ---------------------------------------------------------------- caso feliz

    [Fact]
    public void Validate_ConDatosMinimos_NoDevuelveErrores()
    {
        var result = ValidarCompleto();
        Assert.Empty(result.Errors);
        Assert.Equal("Panadería San Martín", result.Nombre);
        Assert.Equal("Av. San Martín 1234", result.Direccion);
    }

    [Fact]
    public void Validate_ConTodosLosOpcionales_NoDevuelveErrores()
    {
        var result = EntityValidator.Validate(
            NombreValido, "Una panadería artesanal", "0236-4441234",
            "pan@example.com", "www.panaderia.com", null,
            DireccionValida, DimValida, ZonaValida, EstadoValido);

        Assert.Empty(result.Errors);
        Assert.Equal("Una panadería artesanal", result.Descripcion);
        Assert.Equal("0236-4441234", result.Telefono);
        Assert.Equal("pan@example.com", result.Email);
    }

    // ---------------------------------------------------------------- nombre

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_SinNombre_DevuelveError(string? nombre)
    {
        // No usar ValidarCompleto: su ?? reemplaza null con el valor válido.
        var result = EntityValidator.Validate(
            nombre, null, null, null, null, null,
            DireccionValida, DimValida, ZonaValida, EstadoValido);
        Assert.Contains("El nombre es obligatorio.", result.Errors);
    }

    [Fact]
    public void Validate_NombreMuyLargo_DevuelveError()
    {
        var result = ValidarCompleto(nombre: new string('A', 101));
        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 100"));
    }

    [Theory]
    [InlineData("Panadería & Confitería")]     // & permitido
    [InlineData("O'Brien's")]
    [InlineData("Gral. Alvear")]
    public void Validate_NombresComerciales_NoDevuelveErrores(string nombre)
    {
        var result = ValidarCompleto(nombre: nombre);
        Assert.Empty(result.Errors);
    }

    // ---------------------------------------------------------------- dirección

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Validate_SinDireccion_DevuelveError(string? direccion)
    {
        var result = EntityValidator.Validate(
            NombreValido, null, null, null, null, null,
            direccion, DimValida, ZonaValida, EstadoValido);
        Assert.Contains("La dirección es obligatoria.", result.Errors);
    }

    [Fact]
    public void Validate_DireccionMuyLarga_DevuelveError()
    {
        var result = ValidarCompleto(direccion: new string('A', 201));
        Assert.Contains(result.Errors, e => e.Contains("entre 2 y 200"));
    }

    // ---------------------------------------------------------------- email

    [Theory]
    [InlineData("noesunmail")]
    [InlineData("@sinusuario.com")]
    [InlineData("sin@dominio")]
    public void Validate_EmailInvalido_DevuelveError(string email)
    {
        var result = ValidarCompleto(email: email);
        Assert.Contains(result.Errors, e => e.Contains("email"));
    }

    [Theory]
    [InlineData("user@example.com")]
    [InlineData("pan.adero@mail.com.ar")]
    public void Validate_EmailValido_NoDevuelveError(string email)
    {
        var result = ValidarCompleto(email: email);
        Assert.Empty(result.Errors);
    }

    [Fact]
    public void Validate_EmailVacio_NoDevuelveError()
    {
        // Email es opcional: vacío se convierte a null
        var result = ValidarCompleto(email: "");
        Assert.Empty(result.Errors);
        Assert.Null(result.Email);
    }

    // ---------------------------------------------------------------- descripción

    [Fact]
    public void Validate_DescripcionMuyLarga_DevuelveError()
    {
        var result = ValidarCompleto(descripcion: new string('A', 151));
        Assert.Contains(result.Errors, e => e.Contains("150"));
    }

    [Fact]
    public void Validate_DescripcionVacia_SeConvierteEnNull()
    {
        var result = ValidarCompleto(descripcion: "  ");
        Assert.Null(result.Descripcion);
    }

    // ---------------------------------------------------------------- FK obligatorias

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    [InlineData(-1)]
    public void Validate_SinDimension_DevuelveError(int? dim)
    {
        var result = EntityValidator.Validate(
            NombreValido, null, null, null, null, null,
            DireccionValida, dim, ZonaValida, EstadoValido);
        Assert.Contains("Seleccioná una dimensión.", result.Errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void Validate_SinZona_DevuelveError(int? zona)
    {
        var result = EntityValidator.Validate(
            NombreValido, null, null, null, null, null,
            DireccionValida, DimValida, zona, EstadoValido);
        Assert.Contains("Seleccioná una zona.", result.Errors);
    }

    [Theory]
    [InlineData(null)]
    [InlineData(0)]
    public void Validate_SinEstado_DevuelveError(int? estado)
    {
        var result = EntityValidator.Validate(
            NombreValido, null, null, null, null, null,
            DireccionValida, DimValida, ZonaValida, estado);
        Assert.Contains("Seleccioná un estado.", result.Errors);
    }

    // ---------------------------------------------------------------- errores combinados

    [Fact]
    public void Validate_TodoVacio_AcumulaTodosLosErrores()
    {
        var result = EntityValidator.Validate(null, null, null, null, null, null, null, null, null, null);

        // nombre + dirección + dimensión + zona + estado = 5 errores mínimo
        Assert.True(result.Errors.Count >= 5);
    }

    // ---------------------------------------------------------------- normalización

    [Fact]
    public void Validate_NormalizaEspaciosDelNombre()
    {
        var result = ValidarCompleto(nombre: "  Panadería   San   Martín  ");
        Assert.Equal("Panadería San Martín", result.Nombre);
    }
}
