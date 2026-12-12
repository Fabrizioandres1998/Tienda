using MediatR;

namespace Tienda.Application.Pedidos.Commands.CrearPedido;
//el command lleva todos los atributos que no se asignan en el constructor inicial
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