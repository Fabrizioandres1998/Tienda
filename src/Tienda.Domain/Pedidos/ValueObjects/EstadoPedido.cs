namespace Tienda.Domain.Pedidos;

public enum EstadoPedido
{
    Borrador = 0,
    Confirmado = 1,
    EnPreparacion = 2,
    Enviado = 3,
    Entregado = 4,
    Cancelado = 5
}