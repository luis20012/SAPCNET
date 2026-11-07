using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class EntrepreneurValidatorTests
{
    private const string NombreValido = "María";
    private const string SurnameValido = "González";

    private static EntrepreneurValidator.Result V(
        string? nombre = NombreValido,
        string? surname = SurnameValido,
        string? phone = null,
        string? email = null,
        string? investment = null)
        => EntrepreneurValidator.Validate(nombre, surname, phone, email, investment);

    // ─── Nombre ───

    [Fact]
    public void Nombre_Valido() => Assert.Empty(V().Errors);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Nombre_Vacio(string? nombre) => Assert.Contains(V(nombre: nombre).Errors, e => e.Contains("nombre") && e.Contains("obligatorio"));

    [Fact]
    public void Nombre_MuyCorto() => Assert.Contains(V(nombre: "A").Errors, e => e.Contains("entre"));

    [Fact]
    public void Nombre_MuyLargo() => Assert.Contains(V(nombre: new string('A', 101)).Errors, e => e.Contains("entre"));

    [Fact]
    public void Nombre_Limite100_Ok() => Assert.Empty(V(nombre: new string('A', 100)).Errors);

    [Theory]
    [InlineData("Juan Carlos")]
    [InlineData("O'Brien")]
    [InlineData("María-José")]
    public void Nombre_CaracteresPermitidos(string nombre) => Assert.Empty(V(nombre: nombre).Errors);

    [Theory]
    [InlineData("Test#1")]
    [InlineData("A&B")]
    public void Nombre_CaracteresProhibidos(string nombre) => Assert.Contains(V(nombre: nombre).Errors, e => e.Contains("solo puede"));

    [Fact]
    public void Nombre_Normaliza_Espacios()
    {
        var r = V(nombre: "  Juan   Carlos  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Juan Carlos", r.Nombre);
    }

    // ─── Apellido ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Surname_Vacio(string? surname) => Assert.Contains(V(surname: surname).Errors, e => e.Contains("apellido"));

    [Fact]
    public void Surname_MuyCorto() => Assert.Contains(V(surname: "A").Errors, e => e.Contains("entre"));

    [Fact]
    public void Surname_MuyLargo() => Assert.Contains(V(surname: new string('A', 101)).Errors, e => e.Contains("entre"));

    [Fact]
    public void Surname_Normaliza_Espacios()
    {
        var r = V(surname: "  De   La   Cruz  ");
        Assert.Empty(r.Errors);
        Assert.Equal("De La Cruz", r.Surname);
    }

    // ─── Teléfono (opcional) ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Phone_Vacio_Ok(string? phone) => Assert.Empty(V(phone: phone).Errors);

    [Fact]
    public void Phone_MuyLargo() => Assert.Contains(V(phone: new string('1', 21)).Errors, e => e.Contains("superar"));

    [Fact]
    public void Phone_Limite20_Ok() => Assert.Empty(V(phone: new string('1', 20)).Errors);

    [Fact]
    public void Phone_Vacio_Devuelve_Null() => Assert.Null(V(phone: "   ").Phone);

    // ─── Email (opcional) ───

    [Fact]
    public void Email_Valido() => Assert.Empty(V(email: "test@example.com").Errors);

    [Theory]
    [InlineData("noarroba")]
    [InlineData("@nada.com")]
    public void Email_FormatoInvalido(string email) => Assert.Contains(V(email: email).Errors, e => e.Contains("email"));

    [Fact]
    public void Email_MuyLargo() => Assert.Contains(V(email: new string('a', 90) + "@example.com").Errors, e => e.Contains("superar"));

    [Fact]
    public void Email_Vacio_Devuelve_Null() => Assert.Null(V(email: "").Email);

    // ─── Inversión (opcional) ───

    [Fact]
    public void Investment_Valida()
    {
        var r = V(investment: "50000.50");
        Assert.Empty(r.Errors);
        Assert.Equal(50000.50m, r.Investment);
    }

    [Fact]
    public void Investment_Vacia_Ok() => Assert.Empty(V(investment: "").Errors);

    [Fact]
    public void Investment_Negativa() => Assert.Contains(V(investment: "-100").Errors, e => e.Contains("positivo"));

    [Fact]
    public void Investment_NoNumero() => Assert.Contains(V(investment: "abc").Errors, e => e.Contains("positivo"));

    [Fact]
    public void Investment_Null_Devuelve_Null() => Assert.Null(V(investment: null).Investment);

    // ─── Combinados ───

    [Fact]
    public void Multiples_Errores()
    {
        var r = EntrepreneurValidator.Validate(null, null, null, null, null);
        Assert.True(r.Errors.Count >= 2);
    }
}
