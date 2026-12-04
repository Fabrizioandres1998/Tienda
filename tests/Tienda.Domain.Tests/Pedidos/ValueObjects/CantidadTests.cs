using Tienda.Domain.Common;
using Tienda.Domain.Pedidos.ValueObjects;

namespace Tienda.Domain.Tests.Pedidos.ValueObjects;

public class CantidadTests
{
    [Fact]
    public void Crear_Cantidad_Valida()
    {
        var cantidad = new Cantidad(5);
        Assert.Equal(5, cantidad.Valor);
    }

    [Fact]
    public void Cantidad_Cero_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new Cantidad(0));
    }

    [Fact]
    public void Cantidad_Negativa_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new Cantidad(-3));
    }

    [Fact]
    public void Sumar_Funciona()
    {
        var a = new Cantidad(2);
        var b = new Cantidad(3);
        var total = a.Sumar(b);
        Assert.Equal(5, total.Valor);
    }

    [Fact]
    public void Restar_Funciona()
    {
        var a = new Cantidad(5);
        var b = new Cantidad(3);
        var resultado = a.Restar(b);
        Assert.Equal(2, resultado.Valor);
    }

    [Fact]
    public void Restar_Da_Cero_Lanza_DomainException()
    {
        var a = new Cantidad(3);
        var b = new Cantidad(3);
        Assert.Throws<DomainException>(() => a.Restar(b));
    }
}