using Tienda.Domain.Common;
namespace Tienda.Domain.Pedidos.ValueObjects;

public sealed record Dinero
{
    public int Monto;
    public string Moneda;

    public Dinero(int monto, string moneda)
    {
        if (monto < 0)
        {
            throw new DomainException("El monto no puede ser menor que 0");
        }
        if (moneda.Length != 3)
        {
            throw new DomainException("Respetar formato de moneda 'USD'");
        }

        Monto = monto;
        Moneda = moneda.ToUpperInvariant();
    }

    public Dinero Sumar(Dinero nuevo)
    {
        if (Moneda != nuevo.Moneda)
        {
            throw new DomainException("Las monedas deben ser iguales");
        }
        return new Dinero(Monto + nuevo.Monto, Moneda);
    }

    public Dinero Multiplicar(Dinero nuevo)
    {
        if (nuevo.Monto <= 0)
        {
            throw new DomainException("El monto nuevo no puede ser menor que 0");
        }
        return new Dinero(Monto * nuevo.Monto, Moneda);
    }

}