using JuninComercial.Desktop.Validation;

namespace JuninComercial.Desktop.Tests.Validation;

public class EstablishmentValidatorTests
{
    private const string NombreValido = "Sede Central";
    private const string StreetValido = "Av. San Martín 500";
    private const int DeptValido = 1;
    private const int ZoneValido = 1;

    private static EstablishmentValidator.Result V(
        string? nombre = NombreValido,
        string? street = StreetValido,
        int? dept = DeptValido,
        int? zone = ZoneValido)
        => EstablishmentValidator.Validate(nombre, street, dept, zone);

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
    public void Nombre_Limite255_Ok() => Assert.Empty(V(nombre: new string('A', 255)).Errors);

    [Fact]
    public void Nombre_MuyLargo() => Assert.Contains(V(nombre: new string('A', 256)).Errors, e => e.Contains("entre"));

    [Fact]
    public void Nombre_Normaliza_Espacios()
    {
        var r = V(nombre: "  Sede   Central  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Sede Central", r.Nombre);
    }

    // ─── Dirección (street) ───

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Street_Vacio(string? street) => Assert.Contains(V(street: street).Errors, e => e.Contains("dirección"));

    [Fact]
    public void Street_MuyCorto() => Assert.Contains(V(street: "A").Errors, e => e.Contains("entre"));

    [Fact]
    public void Street_Limite200_Ok() => Assert.Empty(V(street: new string('A', 200)).Errors);

    [Fact]
    public void Street_MuyLargo() => Assert.Contains(V(street: new string('A', 201)).Errors, e => e.Contains("entre"));

    [Fact]
    public void Street_Normaliza_Espacios()
    {
        var r = V(street: "  Av.  San   Martín  ");
        Assert.Empty(r.Errors);
        Assert.Equal("Av. San Martín", r.Street);
    }

    // ─── Departamento ───

    [Fact]
    public void Dept_Null() => Assert.Contains(V(dept: null).Errors, e => e.Contains("departamento"));

    [Fact]
    public void Dept_Zero() => Assert.Contains(V(dept: 0).Errors, e => e.Contains("departamento"));

    [Fact]
    public void Dept_Valido() => Assert.Empty(V(dept: 5).Errors);

    // ─── Zona ───

    [Fact]
    public void Zone_Null() => Assert.Contains(V(zone: null).Errors, e => e.Contains("zona"));

    [Fact]
    public void Zone_Zero() => Assert.Contains(V(zone: 0).Errors, e => e.Contains("zona"));

    [Fact]
    public void Zone_Valido() => Assert.Empty(V(zone: 3).Errors);

    // ─── Combinados ───

    [Fact]
    public void Multiples_Errores()
    {
        var r = EstablishmentValidator.Validate(null, null, null, null);
        Assert.True(r.Errors.Count >= 4);
    }
}
