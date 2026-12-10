
using BranchingLab.Core;
using Xunit;

namespace BranchingLab.Core.Tests;

public class CalculadoraPedidosTests
{
    [Fact]
    public void CalcularSubtotal_ValoresValidos_RetornaTotal()
    {
        var resultado =
            CalculadoraPedidos.CalcularSubtotal(125m, 2);

        Assert.Equal(250m, resultado);
    }

    [Fact]
    public void CalcularSubtotal_CantidadCero_RetornaCero()
    {
        var resultado =
            CalculadoraPedidos.CalcularSubtotal(125m, 0);

        Assert.Equal(0m, resultado);
    }

    [Fact]
    public void CalcularSubtotal_PrecioNegativo_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CalculadoraPedidos.CalcularSubtotal(-10m, 2));
    }

    [Fact]
    public void CalcularSubtotal_Decimales_RedondeaADosPosiciones()
    {
        var resultado =
            CalculadoraPedidos.CalcularSubtotal(10.005m, 1);

        Assert.Equal(10.01m, resultado);
    }

    [Fact]
    public void CalcularSubtotal_ConDescuento_AplicaPorcentaje()
    {
        var resultado = CalculadoraPedidos.CalcularSubtotal(
            100m,
            2,
            descuentoPorcentaje: 10m);

        Assert.Equal(180m, resultado);
    }

    [Fact]
    public void CalcularSubtotal_DescuentoInvalido_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CalculadoraPedidos.CalcularSubtotal(
                100m,
                1,
                descuentoPorcentaje: 101m));
    }


    [Fact]
    public void CalcularSubtotal_ConRecargo_AplicaPorcentaje()
    {
        var resultado = CalculadoraPedidos.CalcularSubtotal(
            100m,
            2,
            recargoPorcentaje: 15m);

        Assert.Equal(230m, resultado);
    }

    [Fact]
    public void CalcularSubtotal_RecargoInvalido_LanzaExcepcion()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            CalculadoraPedidos.CalcularSubtotal(
                100m,
                1,
                recargoPorcentaje: 101m));
    }

}
