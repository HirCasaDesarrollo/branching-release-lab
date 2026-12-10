namespace BranchingLab.Core;

public static class CalculadoraPedidos
{
    public static decimal CalcularSubtotal(
        decimal precioUnitario,
        int cantidad,
        decimal descuentoPorcentaje = 0m,
        decimal recargoPorcentaje = 0m)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(precioUnitario);

        ArgumentOutOfRangeException.ThrowIfNegative(cantidad);

        if (descuentoPorcentaje < 0 || descuentoPorcentaje > 100)
            throw new ArgumentOutOfRangeException(nameof(descuentoPorcentaje));

        if (recargoPorcentaje < 0 || recargoPorcentaje > 100)
            throw new ArgumentOutOfRangeException(nameof(recargoPorcentaje));

        decimal subtotal = precioUnitario * cantidad;

        decimal descuento = subtotal * (descuentoPorcentaje / 100m);

        decimal recargo = subtotal * (recargoPorcentaje / 100m);

        return Math.Round(subtotal - descuento + recargo,
            2,
            MidpointRounding.AwayFromZero);
    }

}
