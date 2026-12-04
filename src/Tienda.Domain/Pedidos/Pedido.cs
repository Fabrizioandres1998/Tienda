using Tienda.Domain.Common;
using Tienda.Domain.Pedidos.ValueObjects;

namespace Tienda.Domain.Pedidos;

public class Pedido
{
    private readonly List<LineaPedido> _lineas = new();

    public Guid Id { get; private set; }
    public Guid ClienteId { get; private set; }
    public EstadoPedido Estado { get; private set; }
    public DireccionEnvio? DireccionEnvio { get; private set; }
    public string Moneda { get; private set; }
    public DateTime FechaCreacion { get; private set; }

    public IReadOnlyList<LineaPedido> Lineas => _lineas.AsReadOnly();

    private Pedido()
    {
        Moneda = string.Empty;
    }

    public Pedido(Guid clienteId, string moneda)
    {
        if (clienteId == Guid.Empty)
            throw new DomainException("El cliente es obligatorio.");

        if (string.IsNullOrWhiteSpace(moneda) || moneda.Length != 3)
            throw new DomainException("La moneda debe ser un código ISO de 3 letras.");

        Id = Guid.NewGuid();
        ClienteId = clienteId;
        Moneda = moneda.ToUpperInvariant();
        Estado = EstadoPedido.Borrador;
        FechaCreacion = DateTime.UtcNow;
    }

    public void AgregarLinea(Guid productoId, string nombreProducto, Cantidad cantidad, Dinero precioUnitario)
    {
        if (Estado != EstadoPedido.Borrador)
            throw new DomainException("Solo se pueden agregar líneas en estado Borrador.");

        if (precioUnitario.Moneda != Moneda)
            throw new DomainException($"La moneda de la línea ({precioUnitario.Moneda}) no coincide con la del pedido ({Moneda}).");

        var linea = new LineaPedido(productoId, nombreProducto, cantidad, precioUnitario);
        _lineas.Add(linea);
    }

    public void QuitarLinea(Guid lineaId)
    {
        if (Estado != EstadoPedido.Borrador)
            throw new DomainException("Solo se pueden quitar líneas en estado Borrador.");

        var linea = _lineas.FirstOrDefault(l => l.Id == lineaId);
        if (linea is null)
            throw new DomainException("La línea no existe en el pedido.");

        _lineas.Remove(linea);
    }

    public void SetDireccionEnvio(DireccionEnvio direccion)
    {
        if (Estado != EstadoPedido.Borrador)
            throw new DomainException("Solo se puede modificar la dirección en estado Borrador.");

        DireccionEnvio = direccion;
    }

    public Dinero Total()
    {
        if (_lineas.Count == 0)
            return Dinero.Cero(Moneda);

        return _lineas.Select(l => l.Subtotal).Aggregate((a, b) => a.Sumar(b));
    }

    public void Confirmar()
    {
        if (Estado != EstadoPedido.Borrador)
            throw new DomainException("Solo se puede confirmar desde Borrador.");

        if (_lineas.Count == 0)
            throw new DomainException("No se puede confirmar un pedido sin líneas.");

        if (DireccionEnvio is null)
            throw new DomainException("No se puede confirmar un pedido sin dirección de envío.");

        Estado = EstadoPedido.Confirmado;
    }

    public void PasarAEnPreparacion()
    {
        if (Estado != EstadoPedido.Confirmado)
            throw new DomainException("Solo se puede pasar a EnPreparacion desde Confirmado.");

        Estado = EstadoPedido.EnPreparacion;
    }

    public void MarcarEnviado()
    {
        if (Estado != EstadoPedido.EnPreparacion)
            throw new DomainException("Solo se puede marcar como Enviado desde EnPreparacion.");

        Estado = EstadoPedido.Enviado;
    }

    public void MarcarEntregado()
    {
        if (Estado != EstadoPedido.Enviado)
            throw new DomainException("Solo se puede marcar como Entregado desde Enviado.");

        Estado = EstadoPedido.Entregado;
    }

    public void Cancelar()
    {
        if (Estado != EstadoPedido.Borrador && Estado != EstadoPedido.Confirmado)
            throw new DomainException("Solo se puede cancelar desde Borrador o Confirmado.");

        Estado = EstadoPedido.Cancelado;
    }
}