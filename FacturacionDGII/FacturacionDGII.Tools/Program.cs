using System;
using System.IO;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using FacturacionDGII.Core.Models;
using FacturacionDGII.Core.Models.ECF;
using FacturacionDGII.Infrastructure.Services;

namespace FacturacionDGII.Tools
{
    /// <summary>
    /// Utilitario para firmar XMLs de forma independiente
    /// Uso: FacturacionDGII.Tools.dll sign <xml_file> <cert_path> <cert_password>
    /// </summary>
    class Program
    {
        static async Task<int> Main(string[] args)
        {
            if (args.Length < 1)
            {
                Console.WriteLine("FacturacionDGII Tools - Utilitario para firmar XMLs de la DGII");
                Console.WriteLine();
                Console.WriteLine("Uso:");
                Console.WriteLine("  sign <xml_file> <cert_path> <cert_password>  - Firma un XML (valida XSD automáticamente)");
                Console.WriteLine("  validate-xsd <xml_file> [ecf_type]           - Valida XML contra XSD");
                Console.WriteLine("  validate <xml_file>                          - Valida estructura XML");
                Console.WriteLine();
                return 1;
            }

            var command = args[0].ToLower();

            try
            {
                switch (command)
                {
                    case "sign":
                        return await SignXml(args);

                    case "validate-xsd":
                        return ValidateXsd(args);

                    case "validate":
                        return ValidateXml(args);

                    default:
                        Console.WriteLine($"Comando desconocido: {command}");
                        return 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return 1;
            }
        }

        static async Task<int> SignXml(string[] args)
        {
            if (args.Length < 4)
            {
                Console.WriteLine("Uso: sign <xml_file> <cert_path> <cert_password> [output_file]");
                return 1;
            }

            string xmlFile = args[1];
            string certPath = args[2];
            string certPass = args[3];
            string? outputFile = args.Length > 4 ? args[4] : null;

            if (!File.Exists(xmlFile))
            {
                Console.WriteLine($"[ERROR] El archivo XML no existe: {xmlFile}");
                return 1;
            }

            if (!File.Exists(certPath))
            {
                Console.WriteLine($"[ERROR] El certificado no existe: {certPath}");
                return 1;
            }

            Console.WriteLine($"[INFO] Leyendo XML: {Path.GetFileName(xmlFile)}");
            string xmlContent = File.ReadAllText(xmlFile);

            Console.WriteLine($"[INFO] Cargando certificado: {Path.GetFileName(certPath)}");
            
            var options = Options.Create(new DgiiOptions
            {
                CertificatePath = certPath,
                CertificatePassword = certPass
            });

            var ecfService = new ECFService(options);

            Console.WriteLine($"[INFO] Firmando XML...");
            string signedXml = ecfService.SignXml(xmlContent);

            if (string.IsNullOrEmpty(signedXml) || signedXml == xmlContent)
            {
                Console.WriteLine("[ERROR] No se pudo firmar el XML");
                return 1;
            }

            string outputPath = outputFile ?? xmlFile.Replace(".xml", "_signed.xml");
            File.WriteAllText(outputPath, signedXml);

            Console.WriteLine($"[OK] XML firmado guardado en: {outputPath}");
            
            // Mostrar resumen de la firma
            if (signedXml.Contains("<Signature>"))
            {
                Console.WriteLine($"[OK] Firma digital agregada correctamente");
            }

            return 0;
        }

        static int ValidateXsd(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Uso: validate-xsd <xml_file> [ecf_type]");
                Console.WriteLine("  ecf_type: 31, 32, 33, 34, 41, 43, 44, 45, 46, 47 (opcional, se auto-detecta)");
                return 1;
            }

            string xmlFile = args[1];
            string? ecfType = args.Length > 2 ? args[2] : null;

            if (!File.Exists(xmlFile))
            {
                Console.WriteLine($"[ERROR] El archivo XML no existe: {xmlFile}");
                return 1;
            }

            Console.WriteLine($"[INFO] Validando XML contra XSD: {Path.GetFileName(xmlFile)}");

            try
            {
                string xmlContent = File.ReadAllText(xmlFile);

                // Auto-detectar tipo de eCF si no se proporcionó
                if (string.IsNullOrEmpty(ecfType))
                {
                    var tempService = new ECFService(Options.Create(new DgiiOptions()));
                    ecfType = tempService.GetEcfTypeFromXml(xmlContent);
                    Console.WriteLine($"[INFO] eCF tipo detectado: {ecfType}");
                }

                // Configurar servicio con ruta XSD
                var xsdPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "XSD");
                var options = Options.Create(new DgiiOptions
                {
                    CertificatePath = "dummy", // No needed for validation
                    CertificatePassword = "dummy"
                });

                var ecfService = new ECFService(options, xsdPath);
                var result = ecfService.ValidateAgainstXsd(xmlContent, ecfType);

                if (result.IsValid)
                {
                    Console.WriteLine($"[OK] {result.Message}");
                    return 0;
                }
                else
                {
                    Console.WriteLine($"[ERROR] XML inválido según esquema XSD eCF-{ecfType}");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"  - {error}");
                    }
                    return 1;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return 1;
            }
        }

        static int ValidateXml(string[] args)
        {
            if (args.Length < 2)
            {
                Console.WriteLine("Uso: validate <xml_file>");
                return 1;
            }

            string xmlFile = args[1];

            if (!File.Exists(xmlFile))
            {
                Console.WriteLine($"[ERROR] El archivo XML no existe: {xmlFile}");
                return 1;
            }

            Console.WriteLine($"[INFO] Validando XML: {Path.GetFileName(xmlFile)}");
            
            try
            {
                string xmlContent = File.ReadAllText(xmlFile);
                
                // Validaciones básicas
                if (!xmlContent.Contains("<?xml"))
                {
                    Console.WriteLine("[ERROR] Falta declaración XML");
                    return 1;
                }

                if (!xmlContent.Contains("<ECF>"))
                {
                    Console.WriteLine("[ERROR] Falta elemento raíz <ECF>");
                    return 1;
                }

                if (!xmlContent.Contains("<Encabezado>"))
                {
                    Console.WriteLine("[ERROR] Falta sección <Encabezado>");
                    return 1;
                }

                if (!xmlContent.Contains("<DetallesItems>"))
                {
                    Console.WriteLine("[ERROR] Falta sección <DetallesItems>");
                    return 1;
                }

                // Extraer eNCF para mostrar
                int eNCFStart = xmlContent.IndexOf("<eNCF>") + 6;
                int eNCFEnd = xmlContent.IndexOf("</eNCF>");
                if (eNCFStart > 5 && eNCFEnd > eNCFStart)
                {
                    string eNCF = xmlContent.Substring(eNCFStart, eNCFEnd - eNCFStart);
                    Console.WriteLine($"[OK] eNCF: {eNCF}");
                }

                // Verificar si está firmado
                if (xmlContent.Contains("<Signature>"))
                {
                    Console.WriteLine($"[OK] XML ya está firmado");
                }
                else
                {
                    Console.WriteLine($"[INFO] XML sin firmar");
                }

                Console.WriteLine($"[OK] Estructura XML válida");
                return 0;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[ERROR] {ex.Message}");
                return 1;
            }
        }
    }
}
