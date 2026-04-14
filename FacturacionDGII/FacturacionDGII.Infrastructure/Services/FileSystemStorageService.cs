using System.IO;
using System.Threading.Tasks;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using Microsoft.Extensions.Options;

namespace FacturacionDGII.Infrastructure.Services
{
    public class FileSystemStorageService : IStorageService
    {
        private readonly string _basePath;

        public FileSystemStorageService(IOptions<DgiiOptions> options)
        {
            _basePath = Path.IsPathRooted(options.Value.StoragePath) 
                ? options.Value.StoragePath 
                : Path.Combine(Directory.GetCurrentDirectory(), options.Value.StoragePath);

            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        public async Task<string> SaveXmlAsync(string fileName, string content)
        {
            string filePath = Path.Combine(_basePath, fileName);
            await File.WriteAllTextAsync(filePath, content);
            return filePath;
        }

        public async Task<string> GetXmlAsync(string fileName)
        {
            string filePath = Path.Combine(_basePath, fileName);
            if (File.Exists(filePath))
            {
                return await File.ReadAllTextAsync(filePath);
            }
            return null;
        }

        public bool Exists(string fileName)
        {
            return File.Exists(Path.Combine(_basePath, fileName));
        }

        public Task<int> ClearXmlFilesAsync()
        {
            if (!Directory.Exists(_basePath))
            {
                return Task.FromResult(0);
            }

            var deletedCount = 0;
            foreach (var filePath in Directory.EnumerateFiles(_basePath, "*.xml", SearchOption.TopDirectoryOnly))
            {
                try
                {
                    File.Delete(filePath);
                    deletedCount++;
                }
                catch
                {
                    // Si un archivo estÃ¡ bloqueado, seguimos con los demÃ¡s.
                }
            }

            return Task.FromResult(deletedCount);
        }
    }
}
