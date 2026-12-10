namespace BranchingLab.Core;

public static class CalculadoraPedidos
{

    public static decimal CalcularSubtotal(
        decimal precioUnitario,
        int cantidad,
        decimal recargoPorcentaje = 0m)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(precioUnitario);

        ArgumentOutOfRangeException.ThrowIfNegative(cantidad);

        if (recargoPorcentaje < 0 || recargoPorcentaje > 100)
            throw new ArgumentOutOfRangeException(nameof(recargoPorcentaje));

        decimal subtotal = precioUnitario * cantidad;
        decimal recargo = subtotal * recargoPorcentaje / 100m;

        return Math.Round(
            subtotal + recargo,
            2,
            MidpointRounding.AwayFromZero);
    }

}
