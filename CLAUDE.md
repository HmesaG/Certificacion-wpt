# CLAUDE.md

This file provides guidance to Claude Code (claude.ai/code) when working with code in this repository.

## Project Overview

Sistema e-CF DGII — Plataforma .NET para la emisión, firma digital, envío y seguimiento de Comprobantes Fiscales Electrónicos (e-CF) ante la Dirección General de Impuestos Internos (DGII) de la República Dominicana.

**Important:** This is a stable, validated certification system. Read `AGENTS.md` before modifying ECF/RFCE flows, UI, storage, or DGII endpoints.

## Architecture

Clean Architecture with three layers:

```
FacturacionDGII/
├── FacturacionDGII.Api/            # ASP.NET Core Web API + static portal
│   ├── BackgroundServices/         # ECF status polling
│   ├── Controllers/                # REST endpoints
│   └── wwwroot/                    # Portal web (HTML/CSS/JS)
├── FacturacionDGII.Core/           # Domain: models, interfaces
└── FacturacionDGII.Infrastructure/ # Services: DGII API, XML signing, Excel, DB
```

Key patterns:
- **Dependency Injection**: Scoped services for business logic, Singletons for stateless services and token cache
- **Resilient HTTP**: Polly with exponential backoff (2s, 4s, 8s) and circuit breaker (5 failures/60s)
- **Multi-tenancy**: Empresa entity supports multiple emitters with separate certificates

## Build and Run

```bash
# Build solution
cd FacturacionDGII
dotnet build

# Run API (with hot reload)
cd FacturacionDGII.Api
dotnet run
# Portal at https://localhost:5001

# Run tests
cd FacturacionDGII.Tests
dotnet test

# Run single test
dotnet test --filter "FullyQualifiedName~TestName"
```

## Configuration

Environment variables (preferred) or `appsettings.Development.json`:

```bash
# Windows PowerShell
$env:DgiiConfig__CertificatePath="C:\path\to\cert.p12"
$env:DgiiConfig__CertificatePassword="password"
$env:ConnectionStrings__DefaultConnection="Server=..."
```

See `.env.example` for all options. Never commit certificates or credentials.

## Key Domain Concepts

**ECF (e-CF)**: Electronic Tax Voucher — individual invoices (E31-E47 types)
**RFCE**: Commercial Approval — for received invoices (separate flow)
**ACECF**: Commercial Approval e-CF

Storage paths (configured in `DgiiOptions`):
- `StoredXMLs/` — Signed ECF XMLs
- `StoredRFCEs/` — RFCE documents
- `StoredACECFs/` / `StoredACECFsSigned/` — ACECF documents

## Critical Service Interfaces

- `IECFService` — ECF generation, signing, sending, status checking
- `IDgiiXmlSigner` — Digital XML signing with .p12 certificate
- `ITokenService` — DGII authentication (cached per session)
- `IDgiiHttpClient` — HTTP client for DGII API calls
- `IRfceDocumentService` / `IAcecfDocumentService` — RFCE/ACECF flows

## DGII API Flow

1. **Authentication**: GET seed → Sign XML → POST signed seed → Get Bearer token
2. **Send**: POST signed ECF XML → Receive TrackId
3. **Polling**: Background service queries status by TrackId until accepted/rejected

Environments: `Test` | `Certification` | `Production` (configured via `DgiiConfig:Environment`)

## Database

EF Core with SQL Server. Key entities:
- `EcfDocument` — Tracks all sent documents with DGII response
- `Empresa` — Multi-emitter support with per-company certificates

Run migrations:
```bash
dotnet ef migrations add MigrationName --project FacturacionDGII.Infrastructure --startup-project FacturacionDGII.Api
dotnet ef database update --project FacturacionDGII.Infrastructure --startup-project FacturacionDGII.Api
```

## Python Tools

Auxiliary scripts in `tools/python/`:
```bash
cd tools/python
pip install -r requirements.txt
python generate_modular.py        # Generate ECF XMLs from Excel
python firmar_y_validar_todos.py  # Sign and validate against XSD
```

## Protected Areas (See AGENTS.md)

- ECF/RFCE flow separation and UI logic
- `FacturacionController.cs` endpoints
- `EcfPollingBackgroundService.cs` polling logic
- Storage folder structure
- DGII endpoint URLs in `appsettings.json`

Any changes to these require explicit user authorization.
