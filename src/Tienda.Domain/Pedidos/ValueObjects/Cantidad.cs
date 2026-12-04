using Tienda.Domain.Common;

namespace Tienda.Domain.Pedidos.ValueObjects;

public sealed record Cantidad
{
    public int Valor { get; }

    public Cantidad(int valor)
    {
        if (valor <= 0)
            throw new DomainException("La cantidad debe ser mayor a cero.");

        Valor = valor;
    }

    public Cantidad Sumar(Cantidad otra) => new(Valor + otra.Valor);

    public Cantidad Restar(Cantidad otra)
    {
        var resultado = Valor - otra.Valor;
        if (resultado <= 0)
            throw new DomainException("La cantidad resultante debe ser mayor a cero.");

        return new Cantidad(resultado);
    }

    public override string ToString() => Valor.ToString();
}