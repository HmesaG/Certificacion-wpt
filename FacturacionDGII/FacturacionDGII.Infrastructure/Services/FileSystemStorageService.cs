using System;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace FacturacionDGII.Infrastructure.Services
{
    public class FileSystemStorageService : IStorageService
    {
        private readonly string _basePath;
        private readonly ILogger<FileSystemStorageService>? _logger;

        // Estructura jerárquica: Empresas/{RNC}/{TipoDocumento}/
        private static readonly Dictionary<DocumentType, string> DocumentTypeFolders = new()
        {
            { DocumentType.ECF, "ECFs/Generated" },
            { DocumentType.ECF_Signed, "ECFs/Signed" },
            { DocumentType.RFCE, "RFCEs" },
            { DocumentType.ACECF, "ACECFs/Unsigned" },
            { DocumentType.ACECF_Signed, "ACECFs/Signed" },
            { DocumentType.Logs, "Logs" },
            { DocumentType.Certificates, "Certificates" }
        };

        public FileSystemStorageService(IOptions<DgiiOptions> options, ILogger<FileSystemStorageService>? logger = null)
        {
            _basePath = Path.IsPathRooted(options.Value.StoragePath)
                ? options.Value.StoragePath
                : Path.Combine(Directory.GetCurrentDirectory(), options.Value.StoragePath);
            _logger = logger;

            if (!Directory.Exists(_basePath))
            {
                Directory.CreateDirectory(_basePath);
            }
        }

        // ==================== MÉTODOS LEGACY (sin RNC) ====================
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

        // ==================== MÉTODOS CON RNC (ESTRUCTURA PLANA - LEGACY) ====================
        public async Task<string> SaveXmlAsync(string fileName, string content, string rnc)
        {
            // Redirige a la nueva estructura jerárquica
            return await SaveXmlAsync(fileName, content, rnc, DocumentType.ECF_Signed);
        }

        public async Task<string> GetXmlAsync(string fileName, string rnc)
        {
            // Primero busca en la nueva estructura jerárquica
            var result = await GetXmlAsync(fileName, rnc, DocumentType.ECF_Signed);
            if (result != null) return result;

            // Fallback a estructura plana legacy
            result = await GetXmlAsync(fileName, rnc, DocumentType.ECF);
            if (result != null) return result;

            // Búsqueda amplia en todas las subcarpetas del RNC
            return await FindInRncSubdirectories(fileName, rnc);
        }

        public bool Exists(string fileName, string rnc)
        {
            // Busca en todas las ubicaciones posibles
            if (Exists(fileName, rnc, DocumentType.ECF_Signed)) return true;
            if (Exists(fileName, rnc, DocumentType.ECF)) return true;

            // Búsqueda amplia
            string rncFolder = Path.Combine(_basePath, rnc);
            if (Directory.Exists(rncFolder))
            {
                return Directory.EnumerateFiles(rncFolder, fileName, SearchOption.AllDirectories).Any();
            }
            return false;
        }

        // ==================== NUEVOS MÉTODOS CON JERARQUÍA ====================
        public async Task<string> SaveXmlAsync(string fileName, string content, string rnc, DocumentType docType)
        {
            if (string.IsNullOrWhiteSpace(rnc))
            {
                _logger?.LogWarning("RNC no proporcionado para guardar {FileName}. Usando estructura legacy.", fileName);
                return await SaveXmlAsync(fileName, content);
            }

            // Estructura: Empresas/{RNC}/{TipoDocumento}/filename.xml
            string folderPath = GetOrCreateFolderPath(rnc, docType);
            string filePath = Path.Combine(folderPath, fileName);

            await File.WriteAllTextAsync(filePath, content);
            _logger?.LogDebug("Archivo guardado en: {FilePath}", filePath);
            return filePath;
        }

        public async Task<string> GetXmlAsync(string fileName, string rnc, DocumentType docType)
        {
            string filePath = GetDocumentPath(fileName, rnc, docType);
            if (File.Exists(filePath))
            {
                return await File.ReadAllTextAsync(filePath);
            }
            return null;
        }

        public string GetDocumentPath(string fileName, string rnc, DocumentType docType)
        {
            string folderPath = GetFolderPath(rnc, docType);
            return Path.Combine(folderPath, fileName);
        }

        public bool Exists(string fileName, string rnc, DocumentType docType)
        {
            string filePath = GetDocumentPath(fileName, rnc, docType);
            return File.Exists(filePath);
        }

        public string GetFolderPath(string rnc, DocumentType docType)
        {
            string relativePath = DocumentTypeFolders.TryGetValue(docType, out var folder)
                ? folder
                : "Misc";

            return Path.Combine(_basePath, rnc, relativePath);
        }

        // ==================== UTILIDADES ====================
        public Task<int> ClearXmlFilesAsync()
        {
            if (!Directory.Exists(_basePath))
            {
                return Task.FromResult(0);
            }

            var deletedCount = 0;
            foreach (var filePath in Directory.EnumerateFiles(_basePath, "*.xml", SearchOption.AllDirectories))
            {
                try
                {
                    File.Delete(filePath);
                    deletedCount++;
                }
                catch
                {
                    // Si un archivo está bloqueado, seguimos con los demás.
                }
            }

            return Task.FromResult(deletedCount);
        }

        public Task<int> ClearByRncAsync(string rnc)
        {
            if (string.IsNullOrWhiteSpace(rnc))
            {
                return Task.FromResult(0);
            }

            string rncFolder = Path.Combine(_basePath, rnc);
            if (!Directory.Exists(rncFolder))
            {
                return Task.FromResult(0);
            }

            var deletedCount = 0;
            foreach (var filePath in Directory.EnumerateFiles(rncFolder, "*.xml", SearchOption.AllDirectories))
            {
                try
                {
                    File.Delete(filePath);
                    deletedCount++;
                }
                catch (Exception ex)
                {
                    _logger?.LogWarning(ex, "No se pudo borrar archivo {File}", filePath);
                }
            }

            return Task.FromResult(deletedCount);
        }

        // ==================== MÉTODOS PRIVADOS ====================
        private string GetOrCreateFolderPath(string rnc, DocumentType docType)
        {
            string folderPath = GetFolderPath(rnc, docType);

            if (!Directory.Exists(folderPath))
            {
                Directory.CreateDirectory(folderPath);
                _logger?.LogDebug("Carpeta creada: {FolderPath}", folderPath);
            }

            return folderPath;
        }

        private async Task<string> FindInRncSubdirectories(string fileName, string rnc)
        {
            if (string.IsNullOrWhiteSpace(rnc))
            {
                return await GetXmlAsync(fileName);
            }

            string rncFolder = Path.Combine(_basePath, rnc);
            if (!Directory.Exists(rncFolder))
            {
                return await GetXmlAsync(fileName);
            }

            // Busca en todas las subcarpetas del RNC
            var foundFile = Directory.EnumerateFiles(rncFolder, fileName, SearchOption.AllDirectories).FirstOrDefault();

            if (foundFile != null)
            {
                _logger?.LogDebug("Archivo {FileName} encontrado en: {Path}", fileName, foundFile);
                return await File.ReadAllTextAsync(foundFile);
            }

            // Último fallback: estructura plana legacy en basePath
            return await GetXmlAsync(fileName);
        }
    }
}
