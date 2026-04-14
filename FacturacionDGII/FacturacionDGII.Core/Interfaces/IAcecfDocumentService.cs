using System.Collections.Generic;
using System.Threading.Tasks;
using FacturacionDGII.Core.Models;

namespace FacturacionDGII.Core.Interfaces
{
    public interface IAcecfDocumentService
    {
        Task<int> GenerateFromExcelAsync(string excelPath);
        Task<IReadOnlyList<AcecfDocumentInfo>> ListAsync();
        Task<AcecfDocumentInfo?> GetByEncfAsync(string encf);
        Task<string?> GetXmlContentAsync(string encf, bool signed = false);
        Task<XsdValidationResult> ValidateAsync(string encf, bool signed = false);
        Task<AcecfDocumentInfo> SignAsync(string encf);
        Task<int> ClearAsync();
        Task SaveAsync(AcecfDocumentInfo doc);
    }
}
