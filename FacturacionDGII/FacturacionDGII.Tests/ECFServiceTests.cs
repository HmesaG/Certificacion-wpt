using System;
using System.Collections.Generic;
using System.IO;
using FacturacionDGII.Core.Interfaces;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.DependencyInjection;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Core.Models.ECF;
using FacturacionDGII.Infrastructure.Services;
using Moq;
using Xunit;

namespace FacturacionDGII.Tests
{
    public class ECFServiceTests
    {
        private readonly ECFService _ecfService;
        private readonly DgiiOptions _options;
        private readonly string _repoRoot;

        public ECFServiceTests()
        {
            _repoRoot = ResolveRepoRoot();
            _options = new DgiiOptions
            {
                CertificatePath = "dummy-cert.p12",
                CertificatePassword = "dummy-password",
                Environment = "Certification",
                Endpoints = new DgiiEndpoints
                {
                    Semilla = "https://dgii.gov.do/sicfe/servicios/api/semilla",
                    ValidarSemilla = "https://dgii.gov.do/sicfe/servicios/api/validar",
                    Recepcion = "https://dgii.gov.do/sicfe/servicios/api/recepcion",
                    ConsultaResultado = "https://dgii.gov.do/sicfe/servicios/api/consulta"
                }
            };
            var xsdDirectory = Path.Combine(_repoRoot, "XSD");
            _ecfService = CreateEcfService(_options, xsdDirectory);
        }

        [Fact]
        public void GenerateXml_Ecf31_ShouldReturnValidXml()
        {
            // Arrange
            var ecf = EcfFactory.Create31();
            ecf.Encabezado.IdDoc.eNCF = "E310000000001";
            ecf.Encabezado.IdDoc.FechaVencimientoSecuencia = "31-12-2026";
            ecf.Encabezado.IdDoc.IndicadorMontoGravado = "1";
            ecf.Encabezado.IdDoc.TipoIngresos = "01";
            ecf.Encabezado.IdDoc.TipoPago = "01";
            ecf.Encabezado.Emisor.RNCEmisor = "130252181";
            ecf.Encabezado.Emisor.RazonSocialEmisor = "Test Company SRL";
            ecf.Encabezado.Emisor.DireccionEmisor = "Calle Test #123";
            ecf.Encabezado.Emisor.FechaEmision = DateTime.Now.ToString("dd-MM-yyyy");
            ecf.Encabezado.Comprador.RNCComprador = "130252182";
            ecf.Encabezado.Comprador.RazonSocialComprador = "Cliente Test SA";
            ecf.Encabezado.Totales.MontoGravadoTotal = "100.00";
            ecf.Encabezado.Totales.MontoExento = "0.00";
            ecf.Encabezado.Totales.ITBIS1 = "18";
            ecf.Encabezado.Totales.TotalITBIS = "18.00";
            ecf.Encabezado.Totales.MontoTotal = "118.00";
            ecf.Encabezado.Totales.ValorPagar = "118.00";
            ecf.DetallesItems.Add(new Item31
            {
                NumeroLinea = 1,
                IndicadorFacturacion = "F",
                NombreItem = "Producto Test",
                IndicadorBienoServicio = "B",
                CantidadItem = "1",
                UnidadMedida = "UND",
                PrecioUnitarioItem = "100.00",
                MontoItem = "100.00"
            });

            // Act
            var xml = _ecfService.GenerateXml(ecf);

            // Assert
            Assert.NotNull(xml);
            Assert.StartsWith("<?xml version=\"1.0\"?>", xml);
            Assert.Contains("E310000000001", xml);
            Assert.Contains("130252181", xml);
        }

        [Fact]
        public void GenerateXml_Ecf32_ShouldReturnValidXml()
        {
            // Arrange
            var ecf = EcfFactory.Create32();
            ecf.Encabezado.IdDoc.eNCF = "E320000000001";
            ecf.Encabezado.IdDoc.IndicadorMontoGravado = "1";
            ecf.Encabezado.IdDoc.TipoIngresos = "01";
            ecf.Encabezado.IdDoc.TipoPago = "01";
            ecf.Encabezado.Emisor.RNCEmisor = "130252181";
            ecf.Encabezado.Emisor.RazonSocialEmisor = "Test Company SRL";
            ecf.Encabezado.Emisor.DireccionEmisor = "Calle Test #123";
            ecf.Encabezado.Emisor.FechaEmision = DateTime.Now.ToString("dd-MM-yyyy");
            ecf.Encabezado.Comprador.RNCComprador = "";
            ecf.Encabezado.Comprador.RazonSocialComprador = "CONSUMIDOR FINAL";
            ecf.Encabezado.Totales.MontoTotal = "118.00";
            ecf.Encabezado.Totales.ValorPagar = "118.00";
            ecf.DetallesItems.Add(new Item32
            {
                NumeroLinea = 1,
                NombreItem = "Producto Consumo",
                CantidadItem = "1",
                PrecioUnitarioItem = "118.00",
                MontoItem = "118.00"
            });

            // Act
            var xml = _ecfService.GenerateXml(ecf);

            // Assert
            Assert.NotNull(xml);
            Assert.Contains("E320000000001", xml);
            Assert.Contains("CONSUMIDOR FINAL", xml);
        }

        [Fact]
        public void EcfFactory_Create31_ShouldReturnCorrectType()
        {
            // Act
            var ecf = EcfFactory.Create31();

            // Assert
            Assert.NotNull(ecf);
            Assert.IsType<Ecf31>(ecf);
            Assert.Equal("31", ecf.Encabezado.IdDoc.TipoeCF);
        }

        [Fact]
        public void EcfFactory_CreateByTipo_ShouldReturnCorrectType()
        {
            // Act & Assert
            var ecf31 = EcfFactory.Create("31");
            Assert.IsType<Ecf31>(ecf31);

            var ecf32 = EcfFactory.Create("32");
            Assert.IsType<Ecf32>(ecf32);

            var ecf41 = EcfFactory.Create("41");
            Assert.IsType<Ecf41>(ecf41);
        }

        [Fact]
        public void EcfFactory_GetDescripcion_ShouldReturnCorrectDescription()
        {
            // Act & Assert
            Assert.Equal("Factura de Crédito Fiscal Electrónica", EcfFactory.GetDescripcion("31"));
            Assert.Equal("Factura de Consumo Electrónica", EcfFactory.GetDescripcion("32"));
            Assert.Equal("Nota de Débito Electrónica", EcfFactory.GetDescripcion("33"));
            Assert.Equal("Nota de Crédito Electrónica", EcfFactory.GetDescripcion("34"));
            Assert.Equal("Comprobante de Exportaciones Electrónico", EcfFactory.GetDescripcion("36"));
        }

        [Fact]
        public void GenerateXml_ShouldNotContainNamespaces()
        {
            // Arrange
            var ecf = EcfFactory.Create31();
            ecf.Encabezado.IdDoc.eNCF = "E310000000001";
            ecf.Encabezado.Emisor.RNCEmisor = "130252181";

            // Act
            var xml = _ecfService.GenerateXml(ecf);

            // Assert
            Assert.DoesNotContain("xmlns=", xml);
        }

        [Fact]
        public void GenerateXml_Ecf31_WithAllFields_ShouldReturnValidXml()
        {
            // Arrange - Caso E310000000008
            var ecf = EcfFactory.Create31();
            ecf.Encabezado.IdDoc.TipoeCF = "31";
            ecf.Encabezado.IdDoc.eNCF = "E310000000008";
            ecf.Encabezado.IdDoc.FechaVencimientoSecuencia = "31-12-2028";
            ecf.Encabezado.IdDoc.IndicadorMontoGravado = "1";
            ecf.Encabezado.IdDoc.TipoIngresos = "01";
            ecf.Encabezado.IdDoc.TipoPago = "1";

            ecf.Encabezado.Emisor.RNCEmisor = "130252181";
            ecf.Encabezado.Emisor.RazonSocialEmisor = "DOCUMENTOS ELECTRONICOS DE 02";
            ecf.Encabezado.Emisor.NombreComercial = "DOCUMENTOS ELECTRONICOS DE 02";
            ecf.Encabezado.Emisor.DireccionEmisor = "AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA";
            ecf.Encabezado.Emisor.Municipio = "010100";
            ecf.Encabezado.Emisor.Provincia = "010000";
            ecf.Encabezado.Emisor.CorreoEmisor = "test@test.com";
            ecf.Encabezado.Emisor.WebSite = "www.facturaelectronica.com";
            ecf.Encabezado.Emisor.CodigoVendedor = "AA00000001";
            ecf.Encabezado.Emisor.NumeroFacturaInterna = "123456789016";
            ecf.Encabezado.Emisor.NumeroPedidoInterno = "123456789016";
            ecf.Encabezado.Emisor.ZonaVenta = "NORTE";
            ecf.Encabezado.Emisor.FechaEmision = "01-04-2020";

            ecf.Encabezado.Comprador.RNCComprador = "131880681";
            ecf.Encabezado.Comprador.RazonSocialComprador = "DOCUMENTOS ELECTRONICOS DE 03";
            ecf.Encabezado.Comprador.ContactoComprador = "MARCOS LATIPLOL";
            ecf.Encabezado.Comprador.CorreoComprador = "MARCOSLATIPLOL@KKKK.COM";
            ecf.Encabezado.Comprador.DireccionComprador = "CALLE JACINTO DE LA CONCHA FELIZ ESQUINA 27 DE FEBRERO";
            ecf.Encabezado.Comprador.MunicipioComprador = "010100";
            ecf.Encabezado.Comprador.ProvinciaComprador = "010000";
            ecf.Encabezado.Comprador.FechaEntrega = "10-10-2020";
            ecf.Encabezado.Comprador.FechaOrdenCompra = "10-11-2018";
            ecf.Encabezado.Comprador.NumeroOrdenCompra = "4500352238";
            ecf.Encabezado.Comprador.CodigoInternoComprador = "10633440";

            // Totales con todos los campos
            ecf.Encabezado.Totales.MontoGravadoTotal = "1087.80";
            ecf.Encabezado.Totales.MontoGravadoI1 = "657.63";
            ecf.Encabezado.Totales.MontoGravadoI2 = "430.17";
            ecf.Encabezado.Totales.MontoExento = "230.00";
            ecf.Encabezado.Totales.ITBIS1 = "18";
            ecf.Encabezado.Totales.ITBIS2 = "16";
            ecf.Encabezado.Totales.TotalITBIS = "187.20";
            ecf.Encabezado.Totales.TotalITBIS1 = "118.37";
            ecf.Encabezado.Totales.TotalITBIS2 = "68.83";
            ecf.Encabezado.Totales.MontoTotal = "1505.00";
            ecf.Encabezado.Totales.MontoPeriodo = "1505.00";
            ecf.Encabezado.Totales.ValorPagar = "1505.00";

            // Items con fechas
            ecf.DetallesItems.Add(new Item31
            {
                NumeroLinea = 1,
                IndicadorFacturacion = "1",
                NombreItem = "Gouda Import",
                IndicadorBienoServicio = "1",
                CantidadItem = "1",
                UnidadMedida = "23",
                PrecioUnitarioItem = "179.0000",
                MontoItem = "179.00",
                FechaElaboracion = "20-12-2019",
                FechaVencimientoItem = "10-10-2020"
            });

            // Act
            var xml = _ecfService.GenerateXml(ecf);

            // Assert
            Assert.NotNull(xml);
            Assert.Contains("E310000000008", xml);
            Assert.Contains("430.17", xml); // MontoGravadoI2
            Assert.Contains("230.00", xml); // MontoExento
            Assert.Contains("1505.00", xml); // MontoPeriodo y ValorPagar
            Assert.Contains("20-12-2019", xml); // FechaElaboracion
            Assert.Contains("10-10-2020", xml); // FechaVencimientoItem
        }

        [Fact]
        public void GenerateRfceXml_FromStoredEcf32_ShouldReturnValidRfceXml()
        {
            // Arrange
            var sourceXmlPath = Path.Combine(
                _repoRoot,
                "FacturacionDGII",
                "FacturacionDGII.Api",
                "StoredXMLs",
                "130252181E320000000011.xml");
            var sourceXml = File.ReadAllText(sourceXmlPath);

            // Act
            var rfceXml = _ecfService.GenerateRfceXml(sourceXml);
            var validation = _ecfService.ValidateAgainstXsd(rfceXml, "RFCE32SIGNED");

            // Assert
            Assert.StartsWith("<?xml version=\"1.0\"", rfceXml);
            Assert.Contains("<RFCE>", rfceXml);
            Assert.Contains("<eNCF>E320000000011</eNCF>", rfceXml);
            Assert.Contains("<CodigoSeguridadeCF>", rfceXml);
            Assert.Contains("<Signature xmlns=\"http://www.w3.org/2000/09/xmldsig#\">", rfceXml);
            Assert.True(validation.IsValid, string.Join(Environment.NewLine, validation.Errors));
        }

        [Fact]
        public void GetEcfTypeFromXml_RfceXml_ShouldResolveTo32()
        {
            // Arrange
            var sourceXmlPath = Path.Combine(
                _repoRoot,
                "FacturacionDGII",
                "FacturacionDGII.Api",
                "StoredXMLs",
                "130252181E320000000011.xml");
            var sourceXml = File.ReadAllText(sourceXmlPath);
            var rfceXml = _ecfService.GenerateRfceXml(sourceXml);

            // Act
            var ecfType = _ecfService.GetEcfTypeFromXml(rfceXml);

            // Assert
            Assert.Equal("32", ecfType);
        }

        private static string ResolveRepoRoot()
        {
            var current = new DirectoryInfo(AppContext.BaseDirectory);
            while (current != null)
            {
                if (Directory.Exists(Path.Combine(current.FullName, "XSD")) &&
                    File.Exists(Path.Combine(current.FullName, "FacturacionDGII", "FacturacionDGII.sln")))
                {
                    return current.FullName;
                }

                current = current.Parent;
            }

            throw new DirectoryNotFoundException("No se pudo localizar la raíz del repositorio.");
        }
        private static ECFService CreateEcfService(DgiiOptions options, string xsdDirectory)
        {
            var tokenService = new Mock<ITokenService>();
            var dgiiHttp = new Mock<IDgiiHttpClient>();
            var xmlSigner = new Mock<IDgiiXmlSigner>();
            xmlSigner.Setup(s => s.Sign(It.IsAny<string>()))
                .Returns<string>(xml => {
                    if (xml.EndsWith("</RFCE>")) 
                        return xml.Replace("</RFCE>", "<Signature xmlns=\"http://www.w3.org/2000/09/xmldsig#\">DUMMY</Signature></RFCE>");
                    return xml;
                });

            return new ECFService(
                Options.Create(options),
                tokenService.Object,
                xmlSigner.Object,
                dgiiHttp.Object,
                xsdDirectory);
        }

        private sealed class PassthroughCertificatePasswordProtector : ICertificatePasswordProtector
        {
            public string Protect(string plainText) => plainText;
            public string? Unprotect(string? protectedValue) => protectedValue;
            public bool IsProtected(string? value) => false;
            public bool NeedsReprotection(string? value) => false;
        }
    }
}
