using System.Collections.Generic;
using System.Threading.Tasks;
using FacturacionDGII.Core.Models.ECF;

namespace FacturacionDGII.Core.Interfaces
{
    public interface IExcelMappingService
    {
        Task<List<EcfBase>> MapExcelToEcfs(string excelPath);
    }
}
