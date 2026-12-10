namespace BranchingLab.Core;

public static class CalculadoraEnvios
{
    public static decimal CalcularCostoEnvio(decimal subtotal)
    {
        if (subtotal < 0m)
            throw new ArgumentException(nameof(subtotal));

        return subtotal >= 500m ? 0m : 79m;
    }
}
