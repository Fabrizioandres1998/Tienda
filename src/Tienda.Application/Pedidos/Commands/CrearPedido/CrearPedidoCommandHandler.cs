using MediatR;
using Tienda.Domain.Pedidos;
using Tienda.Domain.Pedidos.ValueObjects;
using Tienda.Domain.Repositories;

namespace Tienda.Application.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommandHandler : IRequestHandler<CrearPedidoCommand, Guid>
{
    private readonly IPedidoRepository _repo;

    // Inyección de dependencias: Aquí el Handler "reúne" la herramienta (el Repositorio)
    public CrearPedidoCommandHandler(IPedidoRepository repo) => _repo = repo;

    public async Task<Guid> Handle(CrearPedidoCommand command, CancellationToken ct)
    {
        // ----------------------------------------------------------------------
        // 1. REÚNE LAS REGLAS DE NEGOCIO (El Dominio)
        // Usa los datos del Command para crear la entidad.
        // El constructor del Pedido se encarga de validar las reglas básicas 
        // (que el cliente no sea nulo, que la moneda tenga 3 letras, etc.).
        // ----------------------------------------------------------------------
        var pedido = new Pedido(command.ClienteId, command.Moneda);

        // Sigue aplicando reglas de negocio: recorre las líneas del Command,
        // las convierte en Value Objects (Cantidad, Dinero) y se las pasa al Pedido.
        // Es el Pedido (el Dominio) el que valida que la moneda coincida o que la cantidad sea correcta.
        foreach (var linea in command.Lineas)
        {
            pedido.AgregarLinea(
                linea.ProductoId,
                linea.NombreProducto,
                new Cantidad(linea.Cantidad),
                new Dinero(linea.PrecioUnitario, command.Moneda));
        }

        // Aplica la regla de negocio para la dirección de envío (si el usuario la envió).
        if (command.DireccionEnvio is not null)
        {
            var dir = command.DireccionEnvio;
            pedido.SetDireccionEnvio(new DireccionEnvio(
                dir.Calle, dir.Numero, dir.Ciudad, dir.Provincia, dir.CodigoPostal, dir.Pais));
        }

        // ----------------------------------------------------------------------
        // 2. REÚNE LAS HERRAMIENTAS (El Repositorio)
        // Una vez que el Dominio ya armó y validó el Pedido, el Handler usa 
        // la interfaz del repositorio para guardarlo en la base de datos (Infraestructura).
        // ----------------------------------------------------------------------
        await _repo.Agregar(pedido, ct);

        // ----------------------------------------------------------------------
        // 3. DEVUELVE EL RESULTADO (El ID)
        // Devuelve el Guid que el Dominio generó al crear el pedido.
        // ----------------------------------------------------------------------
        return pedido.Id;
    }
}