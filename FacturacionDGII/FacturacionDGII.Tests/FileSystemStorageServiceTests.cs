using System;
using System.IO;
using System.Threading.Tasks;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Infrastructure.Services;
using Microsoft.Extensions.Options;
using Xunit;

namespace FacturacionDGII.Tests
{
    public class FileSystemStorageServiceTests
    {
        [Fact]
        public async Task SaveXmlAsync_ShouldStoreEcfAndRfceInSeparatedRoots_ByRnc()
        {
            string tempRoot = Path.Combine(Path.GetTempPath(), "storage-tests-" + Guid.NewGuid().ToString("N"));
            string ecfRoot = Path.Combine(tempRoot, "StoredXMLs");
            string rfceRoot = Path.Combine(tempRoot, "StoredRFCEs");

            try
            {
                var options = new DgiiOptions
                {
                    StoragePath = ecfRoot,
                    RfceStoragePath = rfceRoot,
                    AcecfStoragePath = Path.Combine(tempRoot, "StoredACECFs"),
                    AcecfSignedStoragePath = Path.Combine(tempRoot, "StoredACECFsSigned")
                };

                var storage = new FileSystemStorageService(Options.Create(options));

                string ecfPath = await storage.SaveXmlAsync("130252181E310000000001.xml", "<ECF />", "130252181", DocumentType.ECF_Signed);
                string rfcePath = await storage.SaveXmlAsync("130252181E320000000001.xml", "<RFCE />", "130252181", DocumentType.RFCE);

                Assert.StartsWith(ecfRoot, ecfPath, StringComparison.OrdinalIgnoreCase);
                Assert.StartsWith(rfceRoot, rfcePath, StringComparison.OrdinalIgnoreCase);
                Assert.Contains(Path.Combine("130252181", "ECFs", "Signed"), ecfPath, StringComparison.OrdinalIgnoreCase);
                Assert.Contains("130252181", rfcePath, StringComparison.OrdinalIgnoreCase);
                Assert.DoesNotContain(Path.Combine("ECFs", "Signed"), rfcePath, StringComparison.OrdinalIgnoreCase);
                Assert.True(File.Exists(ecfPath));
                Assert.True(File.Exists(rfcePath));
            }
            finally
            {
                if (Directory.Exists(tempRoot))
                {
                    Directory.Delete(tempRoot, true);
                }
            }
        }
    }
}
