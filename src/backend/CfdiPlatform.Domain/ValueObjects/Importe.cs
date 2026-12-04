using System;
using System.Collections.Generic;
using System.Text;

namespace CfdiPlatform.Domain.ValueObjects;

public sealed record Importe
{
    // SAT (Anexo 20, CFDI 4.0): los importes se redondean a los decimales de la moneda (2 en MXN),
    // incrementando el último dígito cuando el siguiente es 5 o mayor (redondeo alejándose de cero).
    private const int Decimals = 2;

    public decimal Value { get; }

    private Importe(decimal value)
    {
        Value = value;
    }

    public static Importe Calculate(Cantidad cantidad, ValorUnitario valorUnitario)
    {
        ArgumentNullException.ThrowIfNull(cantidad);
        ArgumentNullException.ThrowIfNull(valorUnitario);

        decimal importe = checked(cantidad.Value * valorUnitario.Value);

        return new Importe(Math.Round(importe, Decimals, MidpointRounding.AwayFromZero));
    }
}