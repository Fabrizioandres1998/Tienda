using MediatR;

namespace Tienda.Application.Pedidos.Commands.CrearPedido;

public record CrearPedidoCommand(
    Guid ClienteId,
    string Moneda,
    List<CrearPedidoLineaDto> Lineas,
    CrearPedidoDireccionDto? DireccionEnvio) : IRequest<Guid>;

public record CrearPedidoLineaDto(
    Guid ProductoId,
    string NombreProducto,
    int Cantidad,
    decimal PrecioUnitario);

public record CrearPedidoDireccionDto(
    string Calle,
    string Numero,
    string Ciudad,
    string Provincia,
    string CodigoPostal,
    string Pais);