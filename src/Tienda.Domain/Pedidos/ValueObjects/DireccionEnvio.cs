using Tienda.Domain.Common;

namespace Tienda.Domain.Pedidos.ValueObjects;

public sealed record DireccionEnvio
{
    public string Calle { get; }
    public string Numero { get; }
    public string Ciudad { get; }
    public string Provincia { get; }
    public string CodigoPostal { get; }
    public string Pais { get; }

    public DireccionEnvio(
        string calle,
        string numero,
        string ciudad,
        string provincia,
        string codigoPostal,
        string pais)
    {
        // 1. Normalizar primero
        calle = calle?.Trim() ?? string.Empty;
        numero = numero?.Trim() ?? string.Empty;
        ciudad = ciudad?.Trim() ?? string.Empty;
        provincia = provincia?.Trim() ?? string.Empty;
        codigoPostal = codigoPostal?.Trim().ToUpperInvariant() ?? string.Empty;
        pais = pais?.Trim().ToUpperInvariant() ?? string.Empty;

        // 2. Validar sobre el valor ya normalizado
        if (string.IsNullOrWhiteSpace(calle) || calle.Length > 100)
            throw new DomainException("La calle es obligatoria y no puede superar 100 caracteres.");

        if (string.IsNullOrWhiteSpace(numero) || numero.Length > 10)
            throw new DomainException("El número es obligatorio y no puede superar 10 caracteres.");

        if (string.IsNullOrWhiteSpace(ciudad) || ciudad.Length > 100)
            throw new DomainException("La ciudad es obligatoria y no puede superar 100 caracteres.");

        if (string.IsNullOrWhiteSpace(provincia) || provincia.Length > 100)
            throw new DomainException("La provincia es obligatoria y no puede superar 100 caracteres.");

        if (string.IsNullOrWhiteSpace(codigoPostal) || codigoPostal.Length > 10)
            throw new DomainException("El código postal es obligatorio y no puede superar 10 caracteres.");

        if (string.IsNullOrWhiteSpace(pais) || pais.Length != 2)
            throw new DomainException("El país debe ser un código ISO de 2 letras.");

        // 3. Asignar
        Calle = calle;
        Numero = numero;
        Ciudad = ciudad;
        Provincia = provincia;
        CodigoPostal = codigoPostal;
        Pais = pais;
    }

    public override string ToString()
        => $"{Calle} {Numero}, {Ciudad}, {Provincia} ({CodigoPostal}), {Pais}";
}