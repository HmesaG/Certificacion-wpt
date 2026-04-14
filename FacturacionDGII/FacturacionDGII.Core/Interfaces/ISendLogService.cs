using System.Collections.Generic;
using System.Threading.Tasks;
using FacturacionDGII.Core.Models;

namespace FacturacionDGII.Core.Interfaces
{
    public interface ISendLogService
    {
        Task AppendAsync(SendLogEntry entry);
        Task<IReadOnlyList<SendLogEntry>> GetEntriesAsync(int? limit = null);
        Task ClearAsync();
    }
}
