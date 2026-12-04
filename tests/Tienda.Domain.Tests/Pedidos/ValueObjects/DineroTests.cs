using Tienda.Domain.Common;
using Tienda.Domain.Pedidos.ValueObjects;

namespace Tienda.Domain.Tests.Pedidos.ValueObjects;

public class DineroTests
{
    [Fact]
    public void Crear_Dinero_Valido()
    {
        var dinero = new Dinero(100, "ars");
        Assert.Equal(100, dinero.Monto);
        Assert.Equal("ARS", dinero.Moneda);
    }

    [Fact]
    public void Monto_Negativo_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new Dinero(-1, "ARS"));
    }

    [Fact]
    public void Moneda_Invalida_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new Dinero(10, "AR"));
    }

    [Fact]
    public void Sumar_Mismas_Monedas_Funciona()
    {
        var a = new Dinero(100, "ARS");
        var b = new Dinero(50, "ARS");
        var total = a.Sumar(b);
        Assert.Equal(150, total.Monto);
    }

    [Fact]
    public void Sumar_Distintas_Monedas_Lanza_DomainException()
    {
        var a = new Dinero(100, "ARS");
        var b = new Dinero(50, "USD");
        Assert.Throws<DomainException>(() => a.Sumar(b));
    }

    [Fact]
    public void MultiplicarPor_Funciona()
    {
        var precio = new Dinero(100, "ARS");
        var total = precio.MultiplicarPor(3);
        Assert.Equal(300, total.Monto);
    }
}