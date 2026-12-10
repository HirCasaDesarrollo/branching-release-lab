namespace BranchingLab.Core;

public static class CalculadoraPedidos
{
    public static decimal CalcularSubtotal(decimal precioUnitario, int cantidad)
    {
        if (cantidad < 0)
            throw new ArgumentOutOfRangeException(nameof(cantidad), "La cantidad no puede ser negativa.");

        if (precioUnitario < 0)
            throw new ArgumentOutOfRangeException(nameof(precioUnitario), "El precio unitario no puede ser negativo.");

        return precioUnitario * cantidad;
    }
}
