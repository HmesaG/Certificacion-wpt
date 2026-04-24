# Sistema e-CF DGII — Plataforma de Certificación

Plataforma .NET para la emisión, firma digital, envío y seguimiento de Comprobantes Fiscales Electrónicos (e-CF) ante la Dirección General de Impuestos Internos (DGII) de la República Dominicana.

---

## 🏗️ Arquitectura

```
Certificacion-wpt/
├── FacturacionDGII/
│   ├── FacturacionDGII.Api/            # ASP.NET Core Web API + UI estática
│   │   ├── BackgroundServices/         # Polling de estados e-CF
│   │   ├── Controllers/                # Endpoints REST
│   │   ├── wwwroot/                    # Portal web (HTML/CSS/JS)
│   │   ├── StoredXMLs/                 # XMLs firmados (ignorado en git)
│   │   └── StoredRFCEs/               # RFCEs recibidos (ignorado en git)
│   ├── FacturacionDGII.Core/           # Dominio: modelos, interfaces
│   └── FacturacionDGII.Infrastructure/ # Servicios: DGII, firma, Excel, BD
├── XSD/                                # Esquemas XSD oficiales DGII
└── .env.example                        # Guía de variables de entorno
```

## 🚀 Requisitos

- .NET 8 SDK
- SQL Server (opcional, para persistencia)
- Certificado digital `.p12` emitido por DGII

## ⚙️ Configuración

**Nunca commitear credenciales.** Las credenciales se configuran como variables de entorno:

```bash
# Windows PowerShell
$env:DgiiConfig__CertificatePath = "C:\ruta\al\certificado.p12"
$env:DGII_CERTIFICATE_PASSWORD = "tu_password"
$env:DgiiConfig__CertificatePasswordEnvVar = "DGII_CERTIFICATE_PASSWORD"
$env:Security__ApiKey = "define_una_api_key_larga_y_unica"
$env:Security__AdminApiKey = "define_una_api_key_admin"
$env:Security__CertificatePasswordProtectionKey = "define_una_clave_maestra_larga_y_unica"
```

O bien copiar `.env.example` como referencia y configurar `appsettings.Development.json` localmente (archivo ignorado por git).

Ver `.env.example` para la lista completa de variables requeridas.

## 🏃 Ejecución local

```bash
cd FacturacionDGII/FacturacionDGII.Api
dotnet run
# Portal disponible en https://localhost:5001
```

## 📋 Tipos de e-CF soportados

| Código | Tipo |
|--------|------|
| E31 | Factura de Crédito Fiscal |
| E32 | Factura de Consumo |
| E33 | Nota de Débito |
| E34 | Nota de Crédito |
| E41 | Comprobante de Compras |
| E43 | Gastos Menores |
| E44 | Regímenes Especiales |
| E45 | Gubernamental |
| E47 | Comprobante para Exportaciones |

## 🔐 Flujos principales

- **ECF**: Firma XML → Envío vía API DGII → Polling de estado
- **RFCE**: Aprobación Comercial de facturas recibidas (flujo separado)

## 🛡️ Seguridad

- Certificados `.p12` excluidos del repositorio vía `.gitignore`
- Variables sensibles sólo vía entorno o secrets manager
- `Security:ApiKey` es obligatoria fuera de desarrollo para exponer `/api/*`
- `Security:AdminApiKey` protege operaciones sensibles del portal
- `Security:CertificatePasswordProtectionKey` permite reutilizar contraseñas protegidas entre despliegues
- Token DGII con caché por sesión (renovación automática)

---

*Ambiente de certificación DGII — No usar en producción sin validación previa.*
