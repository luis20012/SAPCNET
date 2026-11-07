using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class UserValidatorTests
{
    private const string FnValido = "María";
    private const string EmailValido = "maria@example.com";

    private static UserValidator.Result V(
        string? fn = FnValido, string? ln = null, string? email = EmailValido, string? phone = null)
        => UserValidator.Validate(fn, ln, email, phone);

    // ─── FirstName ───
    [Fact] public void Fn_Valido() => Assert.Empty(V().Errors);

    [Theory] [InlineData(null)] [InlineData("")] [InlineData("   ")]
    public void Fn_Vacio(string? fn) => Assert.Contains(V(fn: fn).Errors, e => e.Contains("nombre") && e.Contains("obligatorio"));

    [Fact] public void Fn_MuyCorto() => Assert.Contains(V(fn: "A").Errors, e => e.Contains("entre"));
    [Fact] public void Fn_MuyLargo() => Assert.Contains(V(fn: new string('A', 101)).Errors, e => e.Contains("entre"));
    [Fact] public void Fn_Limite100_Ok() => Assert.Empty(V(fn: new string('A', 100)).Errors);

    [Fact]
    public void Fn_Normaliza_Espacios()
    {
        var r = V(fn: "  Juan   Carlos  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Juan Carlos", r.FirstName);
    }

    // ─── LastName (opcional) ───
    [Fact] public void Ln_Vacio_Ok() => Assert.Empty(V(ln: "").Errors);
    [Fact] public void Ln_Null_Ok() => Assert.Null(V(ln: null).LastName);
    [Fact] public void Ln_MuyLargo() => Assert.Contains(V(ln: new string('A', 101)).Errors, e => e.Contains("apellido"));
    [Fact] public void Ln_Caracteres_Invalidos() => Assert.Contains(V(ln: "Test#1").Errors, e => e.Contains("apellido"));

    // ─── Email ───
    [Theory] [InlineData(null)] [InlineData("")] [InlineData("   ")]
    public void Email_Vacio(string? email) => Assert.Contains(V(email: email).Errors, e => e.Contains("email") && e.Contains("obligatorio"));

    [Fact] public void Email_Invalido() => Assert.Contains(V(email: "noarroba").Errors, e => e.Contains("email"));
    [Fact] public void Email_MuyLargo() => Assert.Contains(V(email: new string('a', 140) + "@example.com").Errors, e => e.Contains("superar"));
    [Fact] public void Email_Valido() => Assert.Empty(V(email: "test@example.com").Errors);

    // ─── Phone (opcional) ───
    [Fact] public void Phone_Vacio_Ok() => Assert.Empty(V(phone: "").Errors);
    [Fact] public void Phone_MuyLargo() => Assert.Contains(V(phone: new string('1', 31)).Errors, e => e.Contains("superar"));
    [Fact] public void Phone_Limite30_Ok() => Assert.Empty(V(phone: new string('1', 30)).Errors);

    // ─── Combinados ───
    [Fact]
    public void Multiples_Errores()
    {
        var r = UserValidator.Validate(null, null, null, null);
        Assert.True(r.Errors.Count >= 2);
    }
}
