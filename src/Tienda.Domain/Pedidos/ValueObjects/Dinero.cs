using Tienda.Domain.Common;

namespace Tienda.Domain.Pedidos.ValueObjects;

public sealed record Dinero
{
    public decimal Monto { get; }
    public string Moneda { get; }

    public Dinero(decimal monto, string moneda)
    {
        if (monto < 0)
            throw new DomainException("El monto no puede ser negativo.");

        if (string.IsNullOrWhiteSpace(moneda) || moneda.Length != 3)
            throw new DomainException("La moneda debe ser un código ISO de 3 letras.");

        Monto = monto;
        Moneda = moneda.ToUpperInvariant();
    }

    public static Dinero Cero(string moneda) => new(0, moneda);

    public Dinero Sumar(Dinero otro)
    {
        if (Moneda != otro.Moneda)
            throw new DomainException($"No se pueden sumar montos en {Moneda} y {otro.Moneda}.");

        return new Dinero(Monto + otro.Monto, Moneda);
    }

    public Dinero MultiplicarPor(int cantidad)
    {
        if (cantidad < 0)
            throw new DomainException("La cantidad no puede ser negativa.");

        return new Dinero(Monto * cantidad, Moneda);
    }

    public override string ToString() => $"{Monto:F2} {Moneda}";
}