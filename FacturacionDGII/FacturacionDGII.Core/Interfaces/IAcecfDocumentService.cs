using System.Collections.Generic;
using System.Threading.Tasks;
using FacturacionDGII.Core.Models;

namespace FacturacionDGII.Core.Interfaces
{
    public interface IAcecfDocumentService
    {
        Task<int> GenerateFromExcelAsync(string excelPath, string? rncEmisor = null);
        Task<IReadOnlyList<AcecfDocumentInfo>> ListAsync(string? rncEmisor = null);
        Task<AcecfDocumentInfo?> GetByEncfAsync(string encf, string? rncEmisor = null);
        Task<string?> GetXmlContentAsync(string encf, bool signed = false, string? rncEmisor = null);
        Task<XsdValidationResult> ValidateAsync(string encf, bool signed = false, string? rncEmisor = null);
        Task<AcecfDocumentInfo> SignAsync(string encf, string? rncEmisor = null);
        Task<int> ClearAsync(string? rncEmisor = null);
        Task SaveAsync(AcecfDocumentInfo doc);
    }
}
