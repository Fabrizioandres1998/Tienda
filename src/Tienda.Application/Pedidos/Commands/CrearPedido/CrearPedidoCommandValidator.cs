using FluentValidation;

namespace Tienda.Application.Pedidos.Commands.CrearPedido;

public class CrearPedidoCommandValidator : AbstractValidator<CrearPedidoCommand>
{
    public CrearPedidoCommandValidator()
    {
        RuleFor(x => x.ClienteId)
            .NotEmpty().WithMessage("El cliente es obligatorio.");

        RuleFor(x => x.Moneda)
            .NotEmpty().WithMessage("La moneda es obligatoria.")
            .Length(3).WithMessage("La moneda debe ser un código ISO de 3 letras.");

        RuleFor(x => x.Lineas)
            .NotEmpty().WithMessage("El pedido debe tener al menos una línea.");

        RuleForEach(x => x.Lineas).ChildRules(linea =>
        {
            linea.RuleFor(l => l.ProductoId)
                .NotEmpty().WithMessage("El producto es obligatorio.");

            linea.RuleFor(l => l.NombreProducto)
                .NotEmpty().WithMessage("El nombre del producto es obligatorio.")
                .MaximumLength(200);

            linea.RuleFor(l => l.Cantidad)
                .GreaterThan(0).WithMessage("La cantidad debe ser mayor a cero.");

            linea.RuleFor(l => l.PrecioUnitario)
                .GreaterThanOrEqualTo(0).WithMessage("El precio no puede ser negativo.");
        });

        When(x => x.DireccionEnvio is not null, () =>
        {
            RuleFor(x => x.DireccionEnvio!.Calle).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DireccionEnvio!.Numero).NotEmpty().MaximumLength(10);
            RuleFor(x => x.DireccionEnvio!.Ciudad).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DireccionEnvio!.Provincia).NotEmpty().MaximumLength(100);
            RuleFor(x => x.DireccionEnvio!.CodigoPostal).NotEmpty().MaximumLength(10);
            RuleFor(x => x.DireccionEnvio!.Pais).Length(2);
        });
    }
}