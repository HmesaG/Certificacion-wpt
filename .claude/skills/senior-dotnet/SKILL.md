---
name: senior-dotnet-dgii-core
description: Instrucciones consolidadas de arquitectura limpia, convenciones C# y reglas de negocio para la API de Facturación Electrónica (DGII) y ecosistemas de gestión comercial.
---

# Instrucciones de Programación (.NET Senior)

## 1. Arquitectura y Principios Generales
- **KISS, DRY & SOLID:** Prioriza un diseño simple y legible. Una función debe hacer una sola cosa.
- **Responsabilidades de Directorio:**
  - `Controllers/`: Solo enrutamiento y validación base. Delegan el trabajo; cero lógica de negocio o acceso a datos.
  - `CompanyData/`: Centraliza operaciones de base de datos (Entity Framework/Repositorios).
  - `BackgroundServices/`: Para procesos asíncronos o lotes. Manejo obligatorio de `CancellationToken` para apagados seguros.
  - `Middleware/`: Intercepción global de errores. Retorna respuestas estándar (`ProblemDetails`), nunca el StackTrace.
  - `Helpers/`: Funciones puras e independientes (ej. validación XSD, criptografía).

## 2. Calidad de Código y Estándares C#
- **Nomenclatura:** `PascalCase` (clases/métodos), `camelCase` (variables locales), `_camelCase` (campos privados inyectados).
- **Inyección y Concurrencia:** Uso obligatorio de inyección de dependencias (DI). Toda llamada a BD o APIs externas debe ser `async`/`await`.
- **Documentación:** El código debe ser autoexplicativo; usa comentarios solo para justificar decisiones de diseño complejas.

## 3. Manejo de Errores y Seguridad
- Asume que los inputs y las respuestas de APIs gubernamentales pueden fallar o estar malformados. Aplica validación defensiva.
- Implementa logs estructurados para cada interacción. Si hay un rechazo, el log debe registrar el payload exacto (XML) y el código de error.

## 4. Contexto de Dominio Crítico
- **Precisión Financiera:** Uso obligatorio de `decimal` para todo cálculo monetario (ITBIS, totales, retenciones). Prohibido usar `float` o `double`.
- **Interoperabilidad DGII:** El sistema debe manejar firmemente la validación de esquemas XML, certificados digitales y reintentos automáticos ante intermitencias del gobierno.
- **Escalabilidad de Negocio:** La facturación se integra con operaciones comerciales, automatización de ventas y CRMs (sector hospitalidad/gastronomía). Aplica arquitecturas orientadas a eventos para que la emisión de un e-CF notifique eficientemente a otros módulos sin acoplar el código, soportando proyecciones y acompañamiento operativo a largo plazo.