using System.Collections.Generic;
using System.Threading.Tasks;
using FacturacionDGII.Core.Models;

namespace FacturacionDGII.Core.Interfaces
{
    public interface IRfceDocumentService
    {
        Task<int> GenerateFromExcelAsync(string excelPath);
        Task<IReadOnlyList<RfceDocumentInfo>> ListAsync();
        Task<RfceDocumentInfo?> GetByEncfAsync(string encf);
        Task<string?> GetXmlContentAsync(string encf);
        Task<int> ClearAsync();
    }
}
