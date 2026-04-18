using System.Threading.Tasks;

namespace FacturacionDGII.Core.Interfaces
{
    /// <summary>
    /// Tipos de documentos para organización jerárquica de carpetas
    /// </summary>
    public enum DocumentType
    {
        ECF,
        ECF_Signed,
        RFCE,
        ACECF,
        ACECF_Signed,
        Logs,
        Certificates
    }

    public interface IStorageService
    {
        // Métodos legacy (sin RNC)
        Task<string> SaveXmlAsync(string fileName, string content);
        Task<string> GetXmlAsync(string fileName);
        bool Exists(string fileName);

        // Métodos con RNC (estructura plana - legacy)
        Task<string> SaveXmlAsync(string fileName, string content, string rnc);
        Task<string> GetXmlAsync(string fileName, string rnc);
        bool Exists(string fileName, string rnc);

        // Nuevos métodos con jerarquía: Empresas/{RNC}/{TipoDocumento}/
        Task<string> SaveXmlAsync(string fileName, string content, string rnc, DocumentType docType);
        Task<string> GetXmlAsync(string fileName, string rnc, DocumentType docType);
        string GetDocumentPath(string fileName, string rnc, DocumentType docType);
        bool Exists(string fileName, string rnc, DocumentType docType);

        // Utilidades
        Task<int> ClearXmlFilesAsync();
        Task<int> ClearByRncAsync(string rnc);
        string GetFolderPath(string rnc, DocumentType docType);
    }
}
