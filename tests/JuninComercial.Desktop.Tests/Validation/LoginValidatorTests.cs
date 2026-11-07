using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class LoginValidatorTests
{
    private const string NameValido = "admin";
    private const string PassValida = "secret123";
    private const string TypeValido = "administrador";

    private static LoginValidator.Result V(
        string? name = NameValido, string? pass = PassValida, string? type = TypeValido)
        => LoginValidator.Validate(name, pass, type);

    // ─── Name ───
    [Fact] public void Name_Valido() => Assert.Empty(V().Errors);

    [Theory] [InlineData(null)] [InlineData("")] [InlineData("   ")]
    public void Name_Vacio(string? name) => Assert.Contains(V(name: name).Errors, e => e.Contains("usuario") && e.Contains("obligatorio"));

    [Fact] public void Name_MuyCorto() => Assert.Contains(V(name: "A").Errors, e => e.Contains("entre"));
    [Fact] public void Name_MuyLargo() => Assert.Contains(V(name: new string('A', 51)).Errors, e => e.Contains("entre"));
    [Fact] public void Name_Limite50_Ok() => Assert.Empty(V(name: new string('A', 50)).Errors);

    // ─── Password ───
    [Theory] [InlineData(null)] [InlineData("")]
    public void Pass_Vacia(string? pass) => Assert.Contains(V(pass: pass).Errors, e => e.Contains("contraseña") && e.Contains("obligatoria"));

    [Fact] public void Pass_MuyCorta() => Assert.Contains(V(pass: "abc").Errors, e => e.Contains("entre"));
    [Fact] public void Pass_MuyLarga() => Assert.Contains(V(pass: new string('x', 66)).Errors, e => e.Contains("entre"));
    [Fact] public void Pass_Limite65_Ok() => Assert.Empty(V(pass: new string('x', 65)).Errors);

    // ─── UserType ───
    [Theory] [InlineData(null)] [InlineData("")] [InlineData("   ")]
    public void Type_Vacio(string? type) => Assert.Contains(V(type: type).Errors, e => e.Contains("tipo") && e.Contains("obligatorio"));

    [Fact] public void Type_MuyLargo() => Assert.Contains(V(type: new string('A', 51)).Errors, e => e.Contains("superar"));
    [Fact] public void Type_Limite50_Ok() => Assert.Empty(V(type: new string('A', 50)).Errors);

    // ─── Combinados ───
    [Fact]
    public void Multiples_Errores()
    {
        var r = LoginValidator.Validate(null, null, null);
        Assert.True(r.Errors.Count >= 3);
    }
}
