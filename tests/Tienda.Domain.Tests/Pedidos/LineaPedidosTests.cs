using Tienda.Domain.Common;
using Tienda.Domain.Pedidos;
using Tienda.Domain.Pedidos.ValueObjects;

namespace Tienda.Domain.Tests.Pedidos;

public class LineaPedidoTests
{
    [Fact]
    public void Crear_Linea_Valida()
    {
        var productoId = Guid.NewGuid();
        var linea = new LineaPedido(productoId, "Remera", new Cantidad(2), new Dinero(5000, "ARS"));

        Assert.NotEqual(Guid.Empty, linea.Id);
        Assert.Equal(productoId, linea.ProductoId);
        Assert.Equal("Remera", linea.NombreProducto);
        Assert.Equal(2, linea.Cantidad.Valor);
        Assert.Equal(5000, linea.PrecioUnitario.Monto);
    }

    [Fact]
    public void ProductoId_Vacio_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() =>
            new LineaPedido(Guid.Empty, "Remera", new Cantidad(2), new Dinero(5000, "ARS")));
    }

    [Fact]
    public void NombreProducto_Vacio_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() =>
            new LineaPedido(Guid.NewGuid(), "", new Cantidad(2), new Dinero(5000, "ARS")));
    }

    [Fact]
    public void NombreProducto_Muy_Largo_Lanza_DomainException()
    {
        var nombreLargo = new string('A', 201);
        Assert.Throws<DomainException>(() =>
            new LineaPedido(Guid.NewGuid(), nombreLargo, new Cantidad(2), new Dinero(5000, "ARS")));
    }

    [Fact]
    public void Cantidad_Null_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() =>
            new LineaPedido(Guid.NewGuid(), "Remera", null!, new Dinero(5000, "ARS")));
    }

    [Fact]
    public void PrecioUnitario_Null_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() =>
            new LineaPedido(Guid.NewGuid(), "Remera", new Cantidad(2), null!));
    }

    [Fact]
    public void Subtotal_Se_Calcula_Correctamente()
    {
        var linea = new LineaPedido(Guid.NewGuid(), "Remera", new Cantidad(3), new Dinero(5000, "ARS"));
        Assert.Equal(15000, linea.Subtotal.Monto);
    }

    [Fact]
    public void NombreProducto_Trim_Elimina_Espacios()
    {
        var linea = new LineaPedido(Guid.NewGuid(), "  Remera  ", new Cantidad(2), new Dinero(5000, "ARS"));
        Assert.Equal("Remera", linea.NombreProducto);
    }
}