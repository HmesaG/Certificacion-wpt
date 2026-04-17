using System.Threading.Tasks;
using FacturacionDGII.Core.Models.ECF;
using FacturacionDGII.Core.Models;

namespace FacturacionDGII.Core.Interfaces
{
    public interface IECFService
    {
        string GenerateXml(EcfBase ecf);
        string GenerateRfceXml(string ecfXml);
        Task<string> GetToken(int? empresaId = null);
        Task<string> GetToken(string certPath, string certPass);
        Task<SendResponse> SignAndSend(string xmlContent, string fileName, int? empresaId = null);
        Task<SendResponse> SignAndSendResumenConsumo(string xmlContent, string fileName, int? empresaId = null);
        Task<SendResponse> SendSignedAprobacionComercial(string signedXmlContent, string fileName, int? empresaId = null);
        Task<string> CheckStatus(string token, string trackId, int? empresaId = null);
        string SignXml(string xmlContent, bool validateXsd = true);
        XsdValidationResult ValidateAgainstXsd(string xmlContent, string ecfType);
        string GetEcfTypeFromXml(string xmlContent);
    }
}
