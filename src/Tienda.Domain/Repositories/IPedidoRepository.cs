using Tienda.Domain.Pedidos;

namespace Tienda.Domain.Repositories;

public interface IPedidoRepository
{
    Task<Pedido?> ObtenerPorId(Guid id, CancellationToken ct = default);
    Task Agregar(Pedido pedido, CancellationToken ct = default);
    Task Actualizar(Pedido pedido, CancellationToken ct = default);
}