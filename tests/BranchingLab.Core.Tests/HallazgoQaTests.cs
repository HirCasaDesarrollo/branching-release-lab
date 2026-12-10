using BranchingLab.Core;
using Xunit;

namespace BranchingLab.Core.Tests;

public class HallazgoQaTests
{
    [Fact]
    public void Envio_Exactamente500_EsGratis()
    {
        Assert.Equal(0m, CalculadoraEnvios.CalcularCostoEnvio(500m));
    }
}
