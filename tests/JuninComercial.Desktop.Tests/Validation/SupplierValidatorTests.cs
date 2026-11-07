using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class SupplierValidatorTests
{
    private const string NombreValido = "Distribuidora Norte";
    private const string CuitValido = "20345678901";
    private const string PhoneValido = "0261-4445566";

    private static SupplierValidator.Result V(string? nombre = NombreValido, string? cuit = CuitValido, string? phone = PhoneValido)
        => SupplierValidator.Validate(nombre, cuit, phone);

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
    [InlineData("Proveedor Nro. 1")]
    [InlineData("D'Angelo & Hnos.")]
    [InlineData("Sur, Cba")]
    public void Nombre_CaracteresPermitidos(string nombre) => Assert.Empty(V(nombre: nombre).Errors);

    [Theory]
    [InlineData("Proveedor #1")]
    [InlineData("Test@algo")]
    public void Nombre_CaracteresProhibidos(string nombre) => Assert.Contains(V(nombre: nombre).Errors, e => e.Contains("solo puede"));

    [Fact]
    public void Nombre_SoloNumeros() => Assert.Contains(V(nombre: "12345").Errors, e => e.Contains("solo puede"));

    [Fact]
    public void Nombre_Normaliza_Espacios()
    {
        var r = V(nombre: "  Dos   Espacios  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Dos Espacios", r.Nombre);
    }

    // ─── CUIT ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Cuit_Vacio(string? cuit) => Assert.Contains(V(cuit: cuit).Errors, e => e.Contains("obligatorio"));

    [Theory]
    [InlineData("1234567890")]   // 10 dígitos
    [InlineData("123456789012")] // 12 dígitos
    public void Cuit_LongitudIncorrecta(string cuit) => Assert.Contains(V(cuit: cuit).Errors, e => e.Contains("11 dígitos"));

    [Fact]
    public void Cuit_ConLetras() => Assert.Contains(V(cuit: "2034567890a").Errors, e => e.Contains("11 dígitos"));

    [Fact]
    public void Cuit_ConGuiones_SeNormalizan()
    {
        var r = V(cuit: "20-34567890-1");
        Assert.Empty(r.Errors);
        Assert.Equal("20345678901", r.Cuit);
    }

    [Fact]
    public void Cuit_11Digitos_Ok() => Assert.Empty(V(cuit: "20345678901").Errors);

    // ─── Teléfono (opcional) ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Phone_Vacio_Ok(string? phone) => Assert.Empty(V(phone: phone).Errors);

    [Fact]
    public void Phone_Valido() => Assert.Empty(V(phone: "0261-4445566").Errors);

    [Fact]
    public void Phone_MuyLargo() => Assert.Contains(V(phone: new string('1', 46)).Errors, e => e.Contains("superar"));

    [Fact]
    public void Phone_Limite45_Ok() => Assert.Empty(V(phone: new string('1', 45)).Errors);

    [Fact]
    public void Phone_Vacio_Devuelve_Null()
    {
        var r = V(phone: "   ");
        Assert.Null(r.Phone);
    }

    // ─── Errores combinados ───

    [Fact]
    public void Multiples_Errores()
    {
        var r = SupplierValidator.Validate(null, null, null);
        Assert.True(r.Errors.Count >= 2);
    }
}
