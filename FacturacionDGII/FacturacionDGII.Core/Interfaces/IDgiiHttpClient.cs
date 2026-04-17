using System.Threading.Tasks;

namespace FacturacionDGII.Core.Interfaces
{
    /// <summary>
    /// Abstracción de cliente HTTP hacia la DGII.
    /// Permite aplicar políticas de resiliencia (Polly) de forma centralizada
    /// sin que los servicios de dominio dependan directamente de HttpClient.
    /// </summary>
    public interface IDgiiHttpClient
    {
        /// <summary>
        /// Realiza una petición GET y devuelve el cuerpo como string.
        /// </summary>
        /// <param name="url">URL completa del endpoint.</param>
        /// <param name="bearerToken">Token JWT opcional. Si va null, no se envía cabecera Authorization.</param>
        /// <param name="acceptJson">Si es true, acepta JSON; si false, acepta XML.</param>
        Task<string> GetStringAsync(string url, string? bearerToken = null, bool acceptJson = false);

        /// <summary>
        /// Realiza una petición POST enviando el contenido de un archivo XML como multipart/form-data.
        /// </summary>
        /// <param name="url">URL completa del endpoint.</param>
        /// <param name="filePath">Ruta local del archivo XML a enviar.</param>
        /// <param name="bearerToken">Token JWT opcional.</param>
        Task<DgiiHttpResponse> PostXmlFileAsync(string url, string filePath, string? bearerToken = null);

        /// <summary>
        /// Realiza una petición POST enviando contenido XML como bytes en memoria (sin crear archivos temporales).
        /// </summary>
        /// <param name="url">URL completa del endpoint.</param>
        /// <param name="xmlContent">Contenido XML como string.</param>
        /// <param name="bearerToken">Token JWT opcional.</param>
        Task<DgiiHttpResponse> PostXmlContentAsync(string url, string xmlContent, string? bearerToken = null);
    }

    /// <summary>Resultado unificado de llamadas HTTP a la DGII.</summary>
    public record DgiiHttpResponse(
        bool IsSuccess,
        int StatusCode,
        string Body
    );
}
