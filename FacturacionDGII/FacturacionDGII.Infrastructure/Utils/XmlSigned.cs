using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Security.Cryptography.X509Certificates;
using System.Security.Cryptography.Xml;
using System.Text;
using System.Threading.Tasks;
using System.Xml;

namespace FacturacionDGII.Infrastructure.Utils
{
    public class XmlSigned
    {
        public XmlDocument xmlDocument;
        public X509Certificate2 cert;

        public XmlSigned(XmlDocument xmlDocument, X509Certificate2 cert)
        {
            this.xmlDocument = xmlDocument;
            this.cert = cert;
            SignXmlWithP12();
        }

        private void SignXmlWithP12()
        {

            var rsa = cert.GetRSAPrivateKey();
            if (rsa == null) throw new Exception("No RSA private key found in certificate.");

            // Check if signature already exists and remove it to avoid duplicates
            XmlNamespaceManager ns = new XmlNamespaceManager(this.xmlDocument.NameTable);
            ns.AddNamespace("ds", "http://www.w3.org/2000/09/xmldsig#");
            var existingSignature = this.xmlDocument.SelectSingleNode("//ds:Signature", ns);
            if (existingSignature != null) {
                existingSignature.ParentNode.RemoveChild(existingSignature);
            }

            //Create SignedXml object
            var xmlSigned = new SignedXml(this.xmlDocument);
            xmlSigned.SigningKey = rsa;

            // Use Standard Canonicalization
            xmlSigned.SignedInfo.CanonicalizationMethod = SignedXml.XmlDsigC14NTransformUrl;
            xmlSigned.SignedInfo.SignatureMethod = "http://www.w3.org/2001/04/xmldsig-more#rsa-sha256";

            //Create a reference of the document to be signed 
            var reference = new Reference();
            reference.Uri = ""; // Sign entire document
            reference.DigestMethod = "http://www.w3.org/2001/04/xmlenc#sha256";
            
            var env = new XmlDsigEnvelopedSignatureTransform();
            reference.AddTransform(env);
            
            var c14n = new XmlDsigC14NTransform();
            reference.AddTransform(c14n);

            xmlSigned.AddReference(reference);

            //Set KeyInfo
            var keyInfo = new KeyInfo();
            var clause = new KeyInfoX509Data();
            clause.AddCertificate(cert);
            keyInfo.AddClause(clause);
            xmlSigned.KeyInfo = keyInfo;
            
            xmlSigned.ComputeSignature();
            XmlElement xmlDigitalSignature = xmlSigned.GetXml();

            // DGII requires the signature to be the VERY LAST element inside the root <ECF>
            this.xmlDocument.DocumentElement.AppendChild(xmlDocument.ImportNode(xmlDigitalSignature, true));

        }
    }

}
