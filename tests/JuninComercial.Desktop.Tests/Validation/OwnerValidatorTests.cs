using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class OwnerValidatorTests
{
    private const string NombreValido = "Juan Pérez";
    private const string PhoneValido = "0261-4445566";
    private const string EmailValido = "juan@example.com";
    private const string CuitValido = "12345";
    private const string AddressValido = "Av. San Martín 123";

    private static OwnerValidator.Result V(
        string? nombre = NombreValido,
        string? phone = PhoneValido,
        string? email = EmailValido,
        string? cuit = CuitValido,
        string? address = AddressValido)
        => OwnerValidator.Validate(nombre, phone, email, cuit, address);

    // ─── Nombre ───

    [Fact]
    public void Nombre_Valido() => Assert.Empty(V().Errors);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Nombre_Vacio(string? nombre) => Assert.Contains(V(nombre: nombre).Errors, e => e.Contains("obligatorio"));

    [Fact]
    public void Nombre_MuyCorto() => Assert.Contains(V(nombre: "A").Errors, e => e.Contains("entre"));

    [Fact]
    public void Nombre_MuyLargo() => Assert.Contains(V(nombre: new string('A', 46)).Errors, e => e.Contains("entre"));

    [Fact]
    public void Nombre_Limite45_Ok() => Assert.Empty(V(nombre: new string('A', 45)).Errors);

    [Theory]
    [InlineData("O'Brien & Cía.")]
    [InlineData("López-García")]
    public void Nombre_CaracteresPermitidos(string nombre) => Assert.Empty(V(nombre: nombre).Errors);

    [Theory]
    [InlineData("Test#1")]
    [InlineData("A@B")]
    public void Nombre_CaracteresProhibidos(string nombre) => Assert.Contains(V(nombre: nombre).Errors, e => e.Contains("solo puede"));

    [Fact]
    public void Nombre_Normaliza_Espacios()
    {
        var r = V(nombre: "  Juan   Pérez  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Juan Pérez", r.Nombre);
    }

    // ─── Teléfono (obligatorio) ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Phone_Vacio(string? phone) => Assert.Contains(V(phone: phone).Errors, e => e.Contains("obligatorio"));

    [Fact]
    public void Phone_Valido() => Assert.Empty(V(phone: "0261-4445566").Errors);

    [Fact]
    public void Phone_MuyLargo() => Assert.Contains(V(phone: new string('1', 46)).Errors, e => e.Contains("superar"));

    [Fact]
    public void Phone_Limite45_Ok() => Assert.Empty(V(phone: new string('1', 45)).Errors);

    // ─── Email (opcional) ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Email_Vacio_Ok(string? email) => Assert.Empty(V(email: email).Errors);

    [Fact]
    public void Email_Valido() => Assert.Empty(V(email: "test@example.com").Errors);

    [Theory]
    [InlineData("noarroba")]
    [InlineData("sin@punto")]
    [InlineData("@nada.com")]
    public void Email_FormatoInvalido(string email) => Assert.Contains(V(email: email).Errors, e => e.Contains("email"));

    [Fact]
    public void Email_MuyLargo() => Assert.Contains(V(email: new string('a', 90) + "@example.com").Errors, e => e.Contains("superar"));

    [Fact]
    public void Email_Vacio_Devuelve_Null()
    {
        var r = V(email: "   ");
        Assert.Null(r.Email);
    }

    // ─── CUIT (int obligatorio) ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Cuit_Vacio(string? cuit) => Assert.Contains(V(cuit: cuit).Errors, e => e.Contains("obligatorio"));

    [Theory]
    [InlineData("abc")]
    [InlineData("12.34")]
    public void Cuit_NoNumero(string cuit) => Assert.Contains(V(cuit: cuit).Errors, e => e.Contains("número válido"));

    [Fact]
    public void Cuit_Negativo() => Assert.Contains(V(cuit: "-5").Errors, e => e.Contains("número válido"));

    [Fact]
    public void Cuit_Cero() => Assert.Contains(V(cuit: "0").Errors, e => e.Contains("número válido"));

    [Fact]
    public void Cuit_Valido()
    {
        var r = V(cuit: "20345678");
        Assert.Empty(r.Errors);
        Assert.Equal(20345678, r.Cuit);
    }

    // ─── Dirección (obligatoria) ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Address_Vacio(string? address) => Assert.Contains(V(address: address).Errors, e => e.Contains("obligatoria"));

    [Fact]
    public void Address_MuyCorto() => Assert.Contains(V(address: "A").Errors, e => e.Contains("entre"));

    [Fact]
    public void Address_MuyLargo() => Assert.Contains(V(address: new string('A', 101)).Errors, e => e.Contains("entre"));

    [Fact]
    public void Address_Limite100_Ok() => Assert.Empty(V(address: new string('A', 100)).Errors);

    [Fact]
    public void Address_Normaliza_Espacios()
    {
        var r = V(address: "  Av.  San   Martín  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Av. San Martín", r.Address);
    }

    // ─── Errores combinados ───

    [Fact]
    public void Multiples_Errores()
    {
        var r = OwnerValidator.Validate(null, null, null, null, null);
        Assert.True(r.Errors.Count >= 3); // nombre + phone + cuit + address
    }
}
