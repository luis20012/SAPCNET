using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class CommentValidatorTests
{
    private const string ContentValido = "Excelente servicio, muy recomendable.";
    private const int EntityValida = 1;

    private static CommentValidator.Result V(string? content = ContentValido, int? entity = EntityValida)
        => CommentValidator.Validate(content, entity);

    // ─── Content ───

    [Fact]
    public void Content_Valido() => Assert.Empty(V().Errors);

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Content_Vacio(string? content) => Assert.Contains(V(content: content).Errors, e => e.Contains("obligatorio"));

    [Fact]
    public void Content_MuyCorto() => Assert.Contains(V(content: "A").Errors, e => e.Contains("entre"));

    [Fact]
    public void Content_Limite5000_Ok() => Assert.Empty(V(content: new string('A', 5000)).Errors);

    [Fact]
    public void Content_MuyLargo() => Assert.Contains(V(content: new string('A', 5001)).Errors, e => e.Contains("entre"));

    [Fact]
    public void Content_Normaliza_Espacios()
    {
        var r = V(content: "  Buen   servicio  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Buen servicio", r.Content);
    }

    // ─── Entity ───

    [Fact]
    public void Entity_Null() => Assert.Contains(V(entity: null).Errors, e => e.Contains("entidad"));

    [Fact]
    public void Entity_Zero() => Assert.Contains(V(entity: 0).Errors, e => e.Contains("entidad"));

    [Fact]
    public void Entity_Valida() => Assert.Empty(V(entity: 5).Errors);

    // ─── Combinados ───

    [Fact]
    public void Multiples_Errores()
    {
        var r = CommentValidator.Validate(null, null);
        Assert.True(r.Errors.Count >= 2);
    }
}
