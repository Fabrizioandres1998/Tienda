using Tienda.Domain.Common;
using Tienda.Domain.Pedidos.ValueObjects;

namespace Tienda.Domain.Pedidos;

public class LineaPedido
{
    public Guid Id { get; private set; }
    public Guid ProductoId { get; private set; }
    public string NombreProducto { get; private set; }
    public Cantidad Cantidad { get; private set; }
    public Dinero PrecioUnitario { get; private set; }

    public Dinero Subtotal => PrecioUnitario.MultiplicarPor(Cantidad.Valor);

    private LineaPedido()
    {
        NombreProducto = string.Empty;
        Cantidad = null!;
        PrecioUnitario = null!;
    }

    public LineaPedido(
        Guid productoId,
        string nombreProducto,
        Cantidad cantidad,
        Dinero precioUnitario)
    {
        if (productoId == Guid.Empty)
            throw new DomainException("El producto es obligatorio.");

        if (string.IsNullOrWhiteSpace(nombreProducto) || nombreProducto.Length > 200)
            throw new DomainException("El nombre del producto es obligatorio y no puede superar 200 caracteres.");

        if (cantidad is null)
            throw new DomainException("La cantidad es obligatoria.");

        if (precioUnitario is null)
            throw new DomainException("El precio unitario es obligatorio.");

        Id = Guid.NewGuid();
        ProductoId = productoId;
        NombreProducto = nombreProducto.Trim();
        Cantidad = cantidad;
        PrecioUnitario = precioUnitario;
    }
}