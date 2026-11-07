using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class ProfileValidatorTests
{
    private const string NameValido = "Administrador";

    private static ProfileValidator.Result V(string? name = NameValido, string? desc = null)
        => ProfileValidator.Validate(name, desc);

    // ─── Name ───
    [Fact] public void Name_Valido() => Assert.Empty(V().Errors);

    [Theory] [InlineData(null)] [InlineData("")] [InlineData("   ")]
    public void Name_Vacio(string? name) => Assert.Contains(V(name: name).Errors, e => e.Contains("obligatorio"));

    [Fact] public void Name_MuyCorto() => Assert.Contains(V(name: "A").Errors, e => e.Contains("entre"));
    [Fact] public void Name_MuyLargo() => Assert.Contains(V(name: new string('A', 51)).Errors, e => e.Contains("entre"));
    [Fact] public void Name_Limite50_Ok() => Assert.Empty(V(name: new string('A', 50)).Errors);

    [Fact]
    public void Name_Normaliza_Espacios()
    {
        var r = V(name: "  Super   Admin  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Super Admin", r.Name);
    }

    // ─── Description (opcional) ───
    [Fact] public void Desc_Null_Ok() => Assert.Empty(V(desc: null).Errors);
    [Fact] public void Desc_Vacia_Ok() => Assert.Null(V(desc: "").Description);
    [Fact] public void Desc_MuyLarga() => Assert.Contains(V(desc: new string('A', 5001)).Errors, e => e.Contains("superar"));
    [Fact] public void Desc_Limite5000_Ok() => Assert.Empty(V(desc: new string('A', 5000)).Errors);
}
