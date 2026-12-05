using Tienda.Domain.Common;
using Tienda.Domain.Pedidos;
using Tienda.Domain.Pedidos.ValueObjects;

namespace Tienda.Domain.Tests.Pedidos;

public class PedidoTests
{
    private static Pedido CrearPedidoVacio() => new(Guid.NewGuid(), "ARS");

    private static Pedido CrearPedidoConLineas()
    {
        var pedido = CrearPedidoVacio();
        pedido.AgregarLinea(Guid.NewGuid(), "Remera", new Cantidad(2), new Dinero(5000, "ARS"));
        pedido.AgregarLinea(Guid.NewGuid(), "Pantalón", new Cantidad(1), new Dinero(8000, "ARS"));
        return pedido;
    }

    private static DireccionEnvio DireccionValida() => new(
        "Av. Siempre Viva", "742", "Springfield", "Buenos Aires", "C1425ABC", "AR");

    // ── Constructor ──────────────────────────────────────────

    [Fact]
    public void Crear_Pedido_Valido()
    {
        var clienteId = Guid.NewGuid();
        var pedido = new Pedido(clienteId, "ars");

        Assert.NotEqual(Guid.Empty, pedido.Id);
        Assert.Equal(clienteId, pedido.ClienteId);
        Assert.Equal("ARS", pedido.Moneda);
        Assert.Equal(EstadoPedido.Borrador, pedido.Estado);
        Assert.Empty(pedido.Lineas);
    }

    [Fact]
    public void ClienteId_Vacio_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new Pedido(Guid.Empty, "ARS"));
    }

    [Fact]
    public void Moneda_Invalida_Lanza_DomainException()
    {
        Assert.Throws<DomainException>(() => new Pedido(Guid.NewGuid(), "AR"));
    }

    // ── AgregarLinea ─────────────────────────────────────────

    [Fact]
    public void AgregarLinea_Funciona()
    {
        var pedido = CrearPedidoVacio();
        pedido.AgregarLinea(Guid.NewGuid(), "Remera", new Cantidad(2), new Dinero(5000, "ARS"));

        Assert.Single(pedido.Lineas);
        Assert.Equal("Remera", pedido.Lineas[0].NombreProducto);
    }

    [Fact]
    public void AgregarLinea_Con_Moneda_Distinta_Lanza_DomainException()
    {
        var pedido = CrearPedidoVacio();
        Assert.Throws<DomainException>(() =>
            pedido.AgregarLinea(Guid.NewGuid(), "Remera", new Cantidad(2), new Dinero(5000, "USD")));
    }

    [Fact]
    public void AgregarLinea_Fuera_De_Borrador_Lanza_DomainException()
    {
        var pedido = CrearPedidoConLineas();
        pedido.SetDireccionEnvio(DireccionValida());
        pedido.Confirmar();

        Assert.Throws<DomainException>(() =>
            pedido.AgregarLinea(Guid.NewGuid(), "Medias", new Cantidad(1), new Dinero(1000, "ARS")));
    }

    // ── QuitarLinea ──────────────────────────────────────────

    [Fact]
    public void QuitarLinea_Funciona()
    {
        var pedido = CrearPedidoVacio();
        pedido.AgregarLinea(Guid.NewGuid(), "Remera", new Cantidad(2), new Dinero(5000, "ARS"));
        var lineaId = pedido.Lineas[0].Id;

        pedido.QuitarLinea(lineaId);

        Assert.Empty(pedido.Lineas);
    }

    [Fact]
    public void QuitarLinea_Inexistente_Lanza_DomainException()
    {
        var pedido = CrearPedidoVacio();
        Assert.Throws<DomainException>(() => pedido.QuitarLinea(Guid.NewGuid()));
    }

    // ── Total ────────────────────────────────────────────────

    [Fact]
    public void Total_Sin_Lineas_Es_Cero()
    {
        var pedido = CrearPedidoVacio();
        Assert.Equal(0, pedido.Total().Monto);
        Assert.Equal("ARS", pedido.Total().Moneda);
    }

    [Fact]
    public void Total_Suma_Subtotales()
    {
        var pedido = CrearPedidoConLineas();
        // 2*5000 + 1*8000 = 18000
        Assert.Equal(18000, pedido.Total().Monto);
    }

    // ── Confirmar ────────────────────────────────────────────

    [Fact]
    public void Confirmar_Sin_Lineas_Lanza_DomainException()
    {
        var pedido = CrearPedidoVacio();
        pedido.SetDireccionEnvio(DireccionValida());
        Assert.Throws<DomainException>(() => pedido.Confirmar());
    }

    [Fact]
    public void Confirmar_Sin_Direccion_Lanza_DomainException()
    {
        var pedido = CrearPedidoConLineas();
        Assert.Throws<DomainException>(() => pedido.Confirmar());
    }

    [Fact]
    public void Confirmar_Funciona()
    {
        var pedido = CrearPedidoConLineas();
        pedido.SetDireccionEnvio(DireccionValida());
        pedido.Confirmar();

        Assert.Equal(EstadoPedido.Confirmado, pedido.Estado);
    }

    // ── Transiciones ─────────────────────────────────────────

    [Fact]
    public void Flujo_Completo_Hasta_Entregado()
    {
        var pedido = CrearPedidoConLineas();
        pedido.SetDireccionEnvio(DireccionValida());
        pedido.Confirmar();
        pedido.PasarAEnPreparacion();
        pedido.MarcarEnviado();
        pedido.MarcarEntregado();

        Assert.Equal(EstadoPedido.Entregado, pedido.Estado);
    }

    [Fact]
    public void PasarAEnPreparacion_Desde_Borrador_Lanza_DomainException()
    {
        var pedido = CrearPedidoVacio();
        Assert.Throws<DomainException>(() => pedido.PasarAEnPreparacion());
    }

    [Fact]
    public void MarcarEnviado_Desde_Confirmado_Lanza_DomainException()
    {
        var pedido = CrearPedidoConLineas();
        pedido.SetDireccionEnvio(DireccionValida());
        pedido.Confirmar();

        Assert.Throws<DomainException>(() => pedido.MarcarEnviado());
    }

    // ── Cancelar ─────────────────────────────────────────────

    [Fact]
    public void Cancelar_Desde_Borrador_Funciona()
    {
        var pedido = CrearPedidoVacio();
        pedido.Cancelar();
        Assert.Equal(EstadoPedido.Cancelado, pedido.Estado);
    }

    [Fact]
    public void Cancelar_Desde_Confirmado_Funciona()
    {
        var pedido = CrearPedidoConLineas();
        pedido.SetDireccionEnvio(DireccionValida());
        pedido.Confirmar();
        pedido.Cancelar();
        Assert.Equal(EstadoPedido.Cancelado, pedido.Estado);
    }

    [Fact]
    public void Cancelar_Desde_Enviado_Lanza_DomainException()
    {
        var pedido = CrearPedidoConLineas();
        pedido.SetDireccionEnvio(DireccionValida());
        pedido.Confirmar();
        pedido.PasarAEnPreparacion();
        pedido.MarcarEnviado();

        Assert.Throws<DomainException>(() => pedido.Cancelar());
    }
}