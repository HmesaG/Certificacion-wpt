using System;
using System.IO;
using System.Linq;
using System.Xml.Linq;
using Microsoft.Extensions.Options;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Services;
using Xunit;

namespace FacturacionDGII.Tests
{
    public class RfceDocumentServiceTests
    {
        private readonly string _repoRoot;

        public RfceDocumentServiceTests()
        {
            _repoRoot = ResolveRepoRoot();
        }

        [Fact]
        public async System.Threading.Tasks.Task GenerateFromExcelAsync_ShouldCreateRfceFilesFromRfceSheet()
        {
            string tempDirectory = Path.Combine(Path.GetTempPath(), "rfce-tests-" + Guid.NewGuid().ToString("N"));
            Directory.CreateDirectory(tempDirectory);

            try
            {
                var options = new DgiiOptions
                {
                    StoragePath = "StoredXMLs",
                    RfceStoragePath = tempDirectory,
                    CertificatePath = Path.Combine(_repoRoot, "Certificado", "20240703-1500447-A5GFP98SJ.p12"),
                    CertificatePassword = "Wpt2025001phil"
                };

                var ecfService = new ECFService(Options.Create(options), Path.Combine(_repoRoot, "XSD"));
                var rfceService = new RfceDocumentService(ecfService, Options.Create(options));
                string excelPath = Path.Combine(_repoRoot, "130252181-17032026204438.xlsx");

                int generatedCount = await rfceService.GenerateFromExcelAsync(excelPath);
                var docs = await rfceService.ListAsync();

                Assert.Equal(4, generatedCount);
                Assert.Equal(4, docs.Count);
                Assert.All(docs, doc =>
                {
                    Assert.Equal($"{doc.RncEmisor}{doc.ENcf}.xml", doc.FileName);
                    Assert.EndsWith(".xml", doc.FileName, StringComparison.OrdinalIgnoreCase);
                    Assert.Equal("32", doc.TipoEcf);
                    Assert.NotNull(doc.MontoTotal);
                    Assert.True(doc.MontoTotal < 250000m);
                });

                var firstDoc = docs.First();
                string xml = await File.ReadAllTextAsync(firstDoc.FilePath);
                Assert.Contains("<Signature xmlns=\"http://www.w3.org/2000/09/xmldsig#\">", xml);
                var validation = ecfService.ValidateAgainstXsd(xml, "RFCE32SIGNED");
                Assert.True(validation.IsValid, string.Join(Environment.NewLine, validation.Errors));

                var rfceDoc = XDocument.Parse(xml);
                string encf = rfceDoc.Root?.Element("Encabezado")?.Element("IdDoc")?.Element("eNCF")?.Value ?? string.Empty;
                string codigoSeguridad = rfceDoc.Root?.Element("Encabezado")?.Element("CodigoSeguridadeCF")?.Value ?? string.Empty;
                string sourcePath = Path.Combine(_repoRoot, "FacturacionDGII", "FacturacionDGII.Api", "StoredXMLs", $"130252181{encf}.xml");
                var sourceDoc = XDocument.Load(sourcePath, System.Xml.Linq.LoadOptions.PreserveWhitespace);
                XNamespace ds = "http://www.w3.org/2000/09/xmldsig#";
                string signatureValue = sourceDoc.Root?
                    .Descendants(ds + "SignatureValue")
                    .Select(node => node.Value?.Trim())
                    .FirstOrDefault(value => !string.IsNullOrWhiteSpace(value)) ?? string.Empty;

                Assert.Equal(signatureValue[..6], codigoSeguridad);
            }
            finally
            {
                if (Directory.Exists(tempDirectory))
                {
                    Directory.Delete(tempDirectory, true);
                }
            }
        }

        private static string ResolveRepoRoot()
        {
            var current = new DirectoryInfo(AppContext.BaseDirectory);
            while (current != null)
            {
                if (Directory.Exists(Path.Combine(current.FullName, "XSD")))
                {
                    return current.FullName;
                }

                current = current.Parent;
            }

            throw new DirectoryNotFoundException("No se pudo localizar la raíz del repositorio.");
        }
    }
}
