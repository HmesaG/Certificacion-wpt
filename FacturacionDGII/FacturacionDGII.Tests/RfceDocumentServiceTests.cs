using System;
using System.IO;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Data;
using FacturacionDGII.Infrastructure.Services;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Moq;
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
        public async System.Threading.Tasks.Task GenerateFromExcelAsync_ShouldReturnZero_WhenWorkbookHasNoRfceSheet()
        {
            string tempDirectory = Path.Combine(Path.GetTempPath(), "rfce-tests-" + Guid.NewGuid().ToString("N"));
            string excelPath = Path.Combine(tempDirectory, "sin-rfce.xlsx");
            Directory.CreateDirectory(tempDirectory);

            try
            {
                var options = new DgiiOptions
                {
                    StoragePath = tempDirectory,
                    RfceStoragePath = Path.Combine(tempDirectory, "rfce"),
                    CertificatePath = "dummy-cert.p12",
                    CertificatePassword = "dummy-password"
                };

                var storageService = new FileSystemStorageService(Options.Create(options));
                using var context = CreateDbContext();
                var rfceService = new RfceDocumentService(
                    CreateRfceEcfService(CreateXmlSigner(options)),
                    CreateXmlSigner(options),
                    context,
                    storageService,
                    Options.Create(options),
                    NullLogger<RfceDocumentService>.Instance);

                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    workbook.AddWorksheet("ECF");
                    workbook.SaveAs(excelPath);
                }

                int generatedCount = await rfceService.GenerateFromExcelAsync(excelPath);

                Assert.Equal(0, generatedCount);
            }
            finally
            {
                if (Directory.Exists(tempDirectory)) Directory.Delete(tempDirectory, true);
            }
        }

        [Fact]
        public async System.Threading.Tasks.Task GenerateFromExcelAsync_ShouldCreateRfceFiles_WhenValidExcelProvided()
        {
            // Arrange
            string tempDirectory = Path.Combine(Path.GetTempPath(), "rfce-valid-tests-" + Guid.NewGuid().ToString("N"));
            string excelPath = Path.Combine(tempDirectory, "valid-rfce.xlsx");
            Directory.CreateDirectory(tempDirectory);

            try
            {
                var options = new DgiiOptions
                {
                    StoragePath = tempDirectory,
                    CertificatePath = Path.Combine(_repoRoot, "Certificado", "20240703-1500447-A5GFP98SJ.p12"),
                    CertificatePassword = "Wpt2025001phil"
                };

                // Mocks
                var ecfServiceMock = new Mock<IECFService>();
                ecfServiceMock
                    .Setup(s => s.ValidateAgainstXsd(It.IsAny<string>(), It.IsAny<string>()))
                    .Returns(new XsdValidationResult { IsValid = true });
                ecfServiceMock
                    .Setup(s => s.SignXml(It.IsAny<string>(), It.IsAny<bool>()))
                    .Returns<string, bool>((xml, _) => xml); // Passthrough sign

                var signerMock = new Mock<IDgiiXmlSigner>();
                signerMock.Setup(s => s.Sign(It.IsAny<string>(), It.IsAny<int>())).Returns<string, int>((xml, _) => xml);

                var storageServiceMock = new Mock<IStorageService>();
                storageServiceMock
                    .Setup(s => s.SaveXmlAsync(It.IsAny<string>(), It.IsAny<string>(), It.IsAny<string>(), It.IsAny<DocumentType>()))
                    .ReturnsAsync("fake/path.xml");

                using var context = CreateDbContext();
                var rfceService = new RfceDocumentService(
                    ecfServiceMock.Object,
                    signerMock.Object,
                    context,
                    storageServiceMock.Object,
                    Options.Create(options),
                    NullLogger<RfceDocumentService>.Instance);

                // Create Excel
                using (var workbook = new ClosedXML.Excel.XLWorkbook())
                {
                    var ws = workbook.AddWorksheet("RFCE");
                    ws.Cell(1, 1).Value = "TipoeCF";
                    ws.Cell(1, 2).Value = "ENCF";
                    ws.Cell(1, 3).Value = "MontoTotal";
                    ws.Cell(1, 4).Value = "RNCEmisor";

                    // Row 2: Valid
                    ws.Cell(2, 1).Value = "32";
                    ws.Cell(2, 2).Value = "E320000000001";
                    ws.Cell(2, 3).Value = "100.00";
                    ws.Cell(2, 4).Value = "130252181";

                    // Row 3: Invalid (Monto too high)
                    ws.Cell(3, 1).Value = "32";
                    ws.Cell(3, 2).Value = "E320000000002";
                    ws.Cell(3, 3).Value = "300000.00";
                    ws.Cell(3, 4).Value = "130252181";

                    workbook.SaveAs(excelPath);
                }

                // Act
                int generatedCount = await rfceService.GenerateFromExcelAsync(excelPath);

                // Assert
                Assert.Equal(1, generatedCount);
                storageServiceMock.Verify(s => 
                    s.SaveXmlAsync(It.IsAny<string>(), It.IsAny<string>(), "130252181", DocumentType.RFCE), 
                    Times.Once);
            }
            finally
            {
                if (Directory.Exists(tempDirectory)) Directory.Delete(tempDirectory, true);
            }
        }

        private static IECFService CreateRfceEcfService(IDgiiXmlSigner xmlSigner)
        {
            var ecfService = new Mock<IECFService>();
            ecfService
                .Setup(service => service.SignXml(It.IsAny<string>(), It.IsAny<bool>()))
                .Returns<string, bool>((xmlContent, _) => xmlSigner.Sign(xmlContent));
            ecfService
                .Setup(service => service.ValidateAgainstXsd(It.IsAny<string>(), It.IsAny<string>()))
                .Returns(new XsdValidationResult { IsValid = true });

            return ecfService.Object;
        }

        private static IDgiiXmlSigner CreateXmlSigner(DgiiOptions options)
        {
            var mock = new Mock<IDgiiXmlSigner>();
            mock.Setup(s => s.Sign(It.IsAny<string>())).Returns<string>(xml => xml);
            mock.Setup(s => s.Sign(It.IsAny<string>(), It.IsAny<int>())).Returns<string, int>((xml, _) => xml);
            return mock.Object;
        }

        private static ApplicationDbContext CreateDbContext()
        {
            var dbOptions = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString("N"))
                .Options;

            return new ApplicationDbContext(dbOptions);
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

        private sealed class PassthroughCertificatePasswordProtector : ICertificatePasswordProtector
        {
            public string Protect(string plainText) => plainText;
            public string? Unprotect(string? protectedValue) => protectedValue;
            public bool IsProtected(string? value) => false;
            public bool NeedsReprotection(string? value) => false;
        }
    }
}
