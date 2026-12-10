using BranchingLab.Core;
using Xunit;

namespace BranchingLab.Core.Tests;

public class CalculadoraEnviosTests
{
    [Fact]
    public void Envio_DebajoDe500_Cuesta79()
    {
        Assert.Equal(79m, CalculadoraEnvios.CalcularCostoEnvio(300m));
    }

    [Fact]
    public void Envio_ArribaDe500_EsGratis()
    {
        Assert.Equal(0m, CalculadoraEnvios.CalcularCostoEnvio(600m));
    }
}
