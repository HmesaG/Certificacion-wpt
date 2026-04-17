namespace FacturacionDGII.Core.Interfaces
{
    /// <summary>
    /// Firma digitalmente contenido XML usando el certificado digital DGII (.p12).
    /// </summary>
    public interface IDgiiXmlSigner
    {
        /// <summary>
        /// Firma el XML usando el certificado configurado en DgiiOptions.
        /// </summary>
        /// <param name="xmlContent">XML sin firmar.</param>
        /// <returns>XML firmado con declaración UTF-8 normalizada.</returns>
        string Sign(string xmlContent);

        /// <summary>
        /// Firma el XML usando el certificado de una empresa específica.
        /// </summary>
        string Sign(string xmlContent, int empresaId);

        /// <summary>
        /// Firma el XML usando un certificado explícito.
        /// </summary>
        /// <param name="xmlContent">XML sin firmar.</param>
        /// <param name="certPath">Ruta al archivo .p12.</param>
        /// <param name="certPass">Contraseña del certificado.</param>
        /// <returns>XML firmado con declaración UTF-8 normalizada.</returns>
        string Sign(string xmlContent, string certPath, string certPass);
    }
}
