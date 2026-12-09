using MediatR;
using Tienda.Domain.Pedidos;
using Tienda.Domain.Pedidos.ValueObjects;
using Tienda.Domain.Repositories;

namespace Tienda.Application.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommandHandler : IRequestHandler<CrearPedidoCommand, Guid>
{
    private readonly IPedidoRepository _repo;

    public CrearPedidoCommandHandler(IPedidoRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CrearPedidoCommand command, CancellationToken ct)
    {
        var pedido = new Pedido(command.ClienteId, command.Moneda);

        foreach (var linea in command.Lineas)
        {
            pedido.AgregarLinea(
                linea.ProductoId,
                linea.NombreProducto,
                new Cantidad(linea.Cantidad),
                new Dinero(linea.PrecioUnitario, command.Moneda));
        }

        if (command.DireccionEnvio is not null)
        {
            var dir = command.DireccionEnvio;
            pedido.SetDireccionEnvio(new DireccionEnvio(
                dir.Calle, dir.Numero, dir.Ciudad, dir.Provincia, dir.CodigoPostal, dir.Pais));
        }

        await _repo.Agregar(pedido, ct);

        return pedido.Id;
    }
}