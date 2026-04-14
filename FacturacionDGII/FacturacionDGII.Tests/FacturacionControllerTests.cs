using System.Reflection;
using FacturacionDGII.Api.Controllers;
using FacturacionDGII.Core.Models.ECF;
using Xunit;

namespace FacturacionDGII.Tests
{
    public class FacturacionControllerTests
    {
        [Fact]
        public void BuildInternalTotalsWarning_ShouldNotWarn_WhenMontoExentoExplainsDifference()
        {
            // This regression covers totals that legitimately include exempt amounts.
            var ecf = EcfFactory.Create31();
            ecf.Encabezado.Totales.MontoGravadoTotal = "1087.80";
            ecf.Encabezado.Totales.MontoExento = "230.00";
            ecf.Encabezado.Totales.TotalITBIS = "187.20";
            ecf.Encabezado.Totales.MontoTotal = "1505.00";

            var method = typeof(FacturacionController).GetMethod(
                "BuildInternalTotalsWarning",
                BindingFlags.NonPublic | BindingFlags.Static);

            Assert.NotNull(method);

            var warning = method!.Invoke(null, new object[] { ecf }) as string;

            Assert.Null(warning);
        }

        [Fact]
        public void BuildInternalTotalsWarning_ShouldNotWarn_WhenDifferenceIsOneCent()
        {
            var ecf = EcfFactory.Create45();
            ecf.Encabezado.Totales.MontoGravadoTotal = "180000.00";
            ecf.Encabezado.Totales.TotalITBIS = "49457.67";
            ecf.Encabezado.Totales.MontoImpuestoAdicional = "94764.83";
            ecf.Encabezado.Totales.MontoTotal = "324222.49";

            var method = typeof(FacturacionController).GetMethod(
                "BuildInternalTotalsWarning",
                BindingFlags.NonPublic | BindingFlags.Static);

            Assert.NotNull(method);

            var warning = method!.Invoke(null, new object[] { ecf }) as string;

            Assert.Null(warning);
        }
    }
}
