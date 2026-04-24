using System;
using System.Collections.Generic;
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
        private readonly string _ecfBasePath;
        private readonly string _rfceBasePath;
        private readonly string _acecfBasePath;
        private readonly string _acecfSignedBasePath;
        private readonly ILogger<FileSystemStorageService>? _logger;

        // Estructura jerarquica por raiz: {Root}/{RNC}/{TipoDocumento}/
        private static readonly Dictionary<DocumentType, string> DocumentTypeFolders = new()
        {
            { DocumentType.ECF, Path.Combine("ECFs", "Generated") },
            { DocumentType.ECF_Signed, Path.Combine("ECFs", "Signed") },
            { DocumentType.RFCE, string.Empty },
            { DocumentType.ACECF, "Unsigned" },
            { DocumentType.ACECF_Signed, "Signed" },
            { DocumentType.Logs, "Logs" },
            { DocumentType.Certificates, "Certificates" }
        };

        public FileSystemStorageService(IOptions<DgiiOptions> options, ILogger<FileSystemStorageService>? logger = null)
        {
            _ecfBasePath = ResolvePath(options.Value.StoragePath);
            _rfceBasePath = ResolvePath(options.Value.RfceStoragePath);
            _acecfBasePath = ResolvePath(options.Value.AcecfStoragePath);
            _acecfSignedBasePath = ResolvePath(options.Value.AcecfSignedStoragePath);
            _logger = logger;

            EnsureDirectory(_ecfBasePath);
            EnsureDirectory(_rfceBasePath);
            EnsureDirectory(_acecfBasePath);
            EnsureDirectory(_acecfSignedBasePath);
        }

        // ==================== METODOS LEGACY (sin RNC) ====================
        public async Task<string> SaveXmlAsync(string fileName, string content)
        {
            string filePath = Path.Combine(_ecfBasePath, fileName);
            await File.WriteAllTextAsync(filePath, content);
            return filePath;
        }

        public async Task<string> GetXmlAsync(string fileName)
        {
            string filePath = Path.Combine(_ecfBasePath, fileName);
            if (File.Exists(filePath))
            {
                return await File.ReadAllTextAsync(filePath);
            }

            return null;
        }

        public bool Exists(string fileName)
        {
            return File.Exists(Path.Combine(_ecfBasePath, fileName));
        }

        // ==================== METODOS CON RNC (ESTRUCTURA PLANA - LEGACY) ====================
        public async Task<string> SaveXmlAsync(string fileName, string content, string rnc)
        {
            return await SaveXmlAsync(fileName, content, rnc, DocumentType.ECF_Signed);
        }

        public async Task<string> GetXmlAsync(string fileName, string rnc)
        {
            var result = await GetXmlAsync(fileName, rnc, DocumentType.ECF_Signed);
            if (result != null)
            {
                return result;
            }

            result = await GetXmlAsync(fileName, rnc, DocumentType.ECF);
            if (result != null)
            {
                return result;
            }

            return await FindInRncSubdirectories(fileName, rnc);
        }

        public bool Exists(string fileName, string rnc)
        {
            if (Exists(fileName, rnc, DocumentType.ECF_Signed))
            {
                return true;
            }

            if (Exists(fileName, rnc, DocumentType.ECF))
            {
                return true;
            }

            foreach (var rootPath in GetLegacySearchRoots())
            {
                string rncFolder = Path.Combine(rootPath, rnc);
                if (Directory.Exists(rncFolder) &&
                    Directory.EnumerateFiles(rncFolder, fileName, SearchOption.AllDirectories).Any())
                {
                    return true;
                }
            }

            return false;
        }

        // ==================== NUEVOS METODOS CON JERARQUIA ====================
        public async Task<string> SaveXmlAsync(string fileName, string content, string rnc, DocumentType docType)
        {
            if (string.IsNullOrWhiteSpace(rnc))
            {
                _logger?.LogWarning("RNC no proporcionado para guardar {FileName}. Usando estructura legacy.", fileName);
                return await SaveXmlAsync(fileName, content);
            }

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
            string basePath = GetBasePath(docType);
            string relativePath = DocumentTypeFolders.TryGetValue(docType, out var folder)
                ? folder
                : "Misc";

            if (string.IsNullOrWhiteSpace(rnc))
            {
                return string.IsNullOrWhiteSpace(relativePath)
                    ? basePath
                    : Path.Combine(basePath, relativePath);
            }

            return string.IsNullOrWhiteSpace(relativePath)
                ? Path.Combine(basePath, rnc)
                : Path.Combine(basePath, rnc, relativePath);
        }

        // ==================== UTILIDADES ====================
        public Task<int> ClearXmlFilesAsync()
        {
            return Task.FromResult(DeleteXmlFiles(_ecfBasePath, _acecfBasePath, _acecfSignedBasePath));
        }

        public Task<int> ClearByRncAsync(string rnc)
        {
            if (string.IsNullOrWhiteSpace(rnc))
            {
                return Task.FromResult(0);
            }

            var deletedCount = 0;
            foreach (var rootPath in GetLegacySearchRoots())
            {
                string rncFolder = Path.Combine(rootPath, rnc);
                if (!Directory.Exists(rncFolder))
                {
                    continue;
                }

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
            }

            return Task.FromResult(deletedCount);
        }

        // ==================== METODOS PRIVADOS ====================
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

            foreach (var rootPath in GetLegacySearchRoots())
            {
                string rncFolder = Path.Combine(rootPath, rnc);
                if (!Directory.Exists(rncFolder))
                {
                    continue;
                }

                var foundFile = Directory.EnumerateFiles(rncFolder, fileName, SearchOption.AllDirectories).FirstOrDefault();
                if (foundFile != null)
                {
                    _logger?.LogDebug("Archivo {FileName} encontrado en: {Path}", fileName, foundFile);
                    return await File.ReadAllTextAsync(foundFile);
                }
            }

            return await GetXmlAsync(fileName);
        }

        private string GetBasePath(DocumentType docType)
        {
            return docType switch
            {
                DocumentType.RFCE => _rfceBasePath,
                DocumentType.ACECF => _acecfBasePath,
                DocumentType.ACECF_Signed => _acecfSignedBasePath,
                _ => _ecfBasePath
            };
        }

        private string[] GetLegacySearchRoots()
        {
            return new[]
            {
                _ecfBasePath,
                _rfceBasePath,
                _acecfBasePath,
                _acecfSignedBasePath
            }
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToArray();
        }

        private static string ResolvePath(string configuredPath)
        {
            return Path.IsPathRooted(configuredPath)
                ? configuredPath
                : Path.Combine(Directory.GetCurrentDirectory(), configuredPath);
        }

        private static void EnsureDirectory(string path)
        {
            if (!Directory.Exists(path))
            {
                Directory.CreateDirectory(path);
            }
        }

        private static int DeleteXmlFiles(params string[] roots)
        {
            var deletedCount = 0;

            foreach (var root in roots.Where(Directory.Exists))
            {
                foreach (var filePath in Directory.EnumerateFiles(root, "*.xml", SearchOption.AllDirectories))
                {
                    try
                    {
                        File.Delete(filePath);
                        deletedCount++;
                    }
                    catch
                    {
                        // Si un archivo esta bloqueado, seguimos con los demas.
                    }
                }
            }

            return deletedCount;
        }
    }
}
