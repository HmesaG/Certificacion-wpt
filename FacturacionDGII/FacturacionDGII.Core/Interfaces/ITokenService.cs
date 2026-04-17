using System.Threading.Tasks;

namespace FacturacionDGII.Core.Interfaces
{
    /// <summary>
    /// Gestiona la obtención y caché del token de autenticación DGII.
    /// El token se renueva automáticamente antes de su vencimiento (50 min).
    /// </summary>
    public interface ITokenService
    {
        /// <summary>
        /// Obtiene el token activo usando el certificado configurado en DgiiOptions.
        /// Reutiliza el token cacheado si aún es válido.
        /// </summary>
        Task<string?> GetTokenAsync();

        /// <summary>
        /// Obtiene el token activo para una empresa específica manejada por el sistema.
        /// </summary>
        Task<string?> GetTokenAsync(int empresaId);

        /// <summary>
        /// Obtiene un token usando credenciales de certificado explícitas.
        /// No usa caché — útil para validación puntual o multi-empresa.
        /// </summary>
        Task<string?> GetTokenAsync(string certPath, string certPass);

        /// <summary>Invalida el token en caché forzando renovación en la próxima llamada.</summary>
        void InvalidateCache(int? empresaId = null);
    }
}
