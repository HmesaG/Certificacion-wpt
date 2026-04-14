using System.Threading.Tasks;

namespace FacturacionDGII.Core.Interfaces
{
    public interface IStorageService
    {
        Task<string> SaveXmlAsync(string fileName, string content);
        Task<string> GetXmlAsync(string fileName);
        bool Exists(string fileName);
        Task<int> ClearXmlFilesAsync();
    }
}
