using Tienda.Domain.Common;
using Tienda.Domain.Pedidos.ValueObjects;

namespace Tienda.Domain.Tests.Pedidos.ValueObjects;

public class DireccionEnvioTests
{
    private static DireccionEnvio CrearValida() => new(
        "Av. Siempre Viva",
        "742",
        "Springfield",
        "Buenos Aires",
        "c1425abc",
        "ar");

    [Fact]
    public void Crear_Direccion_Valida()
    {
        var direccion = CrearValida();
        Assert.Equal("Av. Siempre Viva", direccion.Calle);
        Assert.Equal("742", direccion.Numero);
        Assert.Equal("Springfield", direccion.Ciudad);
        Assert.Equal("Buenos Aires", direccion.Provincia);
        Assert.Equal("C1425ABC", direccion.CodigoPostal);   // normalizado a mayúsculas
        Assert.Equal("AR", direccion.Pais);                  // normalizado a mayúsculas
    }

    [Fact]
    public void Calle_Vacia_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new DireccionEnvio(
            "", "742", "Springfield", "Buenos Aires", "C1425ABC", "AR"));
    }

    [Fact]
    public void Calle_Muy_Larga_Lanza_DomainException()
    {
        var calleLarga = new string('A', 101);
        Assert.Throws<DomainException>(() => new DireccionEnvio(
            calleLarga, "742", "Springfield", "Buenos Aires", "C1425ABC", "AR"));
    }

    [Fact]
    public void Numero_Vacio_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new DireccionEnvio(
            "Av. Siempre Viva", "", "Springfield", "Buenos Aires", "C1425ABC", "AR"));
    }

    [Fact]
    public void Pais_Invalido_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new DireccionEnvio(
            "Av. Siempre Viva", "742", "Springfield", "Buenos Aires", "C1425ABC", "ARG"));
    }

    [Fact]
    public void Pais_Vacio_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new DireccionEnvio(
            "Av. Siempre Viva", "742", "Springfield", "Buenos Aires", "C1425ABC", ""));
    }

    [Fact]
    public void CodigoPostal_Vacio_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new DireccionEnvio(
            "Av. Siempre Viva", "742", "Springfield", "Buenos Aires", "", "AR"));
    }

    [Fact]
    public void Trim_Elimina_Espacios()
    {
        var direccion = new DireccionEnvio(
            "  Av. Siempre Viva  ",
            "  742  ",
            "  Springfield  ",
            "  Buenos Aires  ",
            "  c1425abc  ",
            "  ar  ");

        Assert.Equal("Av. Siempre Viva", direccion.Calle);
        Assert.Equal("742", direccion.Numero);
        Assert.Equal("Springfield", direccion.Ciudad);
        Assert.Equal("Buenos Aires", direccion.Provincia);
        Assert.Equal("C1425ABC", direccion.CodigoPostal);
        Assert.Equal("AR", direccion.Pais);
    }

    [Fact]
    public void ToString_Formatea_Correctamente()
    {
        var direccion = CrearValida();
        Assert.Equal("Av. Siempre Viva 742, Springfield, Buenos Aires (C1425ABC), AR", direccion.ToString());
    }
}