using System;
 using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Xml;

namespace FacturacionDGII.Infrastructure.Utils
{
    /// <summary>
    /// Firma digitalmente un documento XML con un certificado X.509 (.p12)
    /// usando RSA-SHA256 y el perfil de firma enveloped exigido por DGII.
    /// </summary>
    public class XmlSigned
    {
        /// <summary>El documento XML ya firmado, listo para serializar.</summary>
        public XmlDocument XmlDocument { get; }

        private readonly X509Certificate2 _cert;

        /// <summary>
        /// Inicializa la instancia y aplica la firma digital inmediatamente.
        /// </summary>
        /// <param name="xmlDocument">Documento XML a firmar.</param>
        /// <param name="cert">Certificado .p12 con clave privada RSA.</param>
        public XmlSigned(XmlDocument xmlDocument, X509Certificate2 cert)
        {
            XmlDocument = xmlDocument ?? throw new ArgumentNullException(nameof(xmlDocument));
            _cert = cert ?? throw new ArgumentNullException(nameof(cert));
            SignXmlWithP12();
        }

        private void SignXmlWithP12()
        {
            var rsa = _cert.GetRSAPrivateKey();
            if (rsa == null) throw new InvalidOperationException("No RSA private key found in certificate.");

            // Remove existing signature to avoid duplicates
            XmlNamespaceManager ns = new XmlNamespaceManager(XmlDocument.NameTable);
            ns.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
            var existingSignature = XmlDocument.SelectSingleNode("//ds:Signature", ns);
            if (existingSignature != null)
            {
                existingSignature.ParentNode!.RemoveChild(existingSignature);
            }

            // Create SignedXml object
            var xmlSigned = new SignedXml(XmlDocument);
            xmlSigned.SigningKey = rsa;
            xmlSigned.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigC14NTransformUrl;
            xmlSigned.SignedInfo.SignatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";

            // Reference to sign entire document
            var reference = new Reference();
            reference.Uri = "";
            reference.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256";
            reference.AddTransform(new XmlDsigEnvelopedSignatureTransform());
            reference.AddTransform(new XmlDsigC14NTransform());
            xmlSigned.AddReference(reference);

            // Set KeyInfo with certificate
            var keyInfo = new KeyInfo();
            var clause = new KeyInfoX509Data();
            clause.AddCertificate(_cert);
            keyInfo.AddClause(clause);
            xmlSigned.KeyInfo = keyInfo;

            // Compute and append signature — DGII requires it as the LAST child of root <ECF>
            xmlSigned.ComputeSignature();
            XmlElement xmlDigitalSignature = xmlSigned.GetXml();
            XmlDocument.DocumentElement!.AppendChild(XmlDocument.ImportNode(xmlDigitalSignature, true));
        }
    }
}
