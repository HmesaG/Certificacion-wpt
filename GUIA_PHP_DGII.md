# Guía de Implementación: Facturación Electrónica DGII (PHP)

Esta guía detalla el flujo necesario para implementar el módulo de facturación electrónica (e-CF y RFCE) en PHP, basándose en la lógica validada en este proyecto.

## 1. Requisitos Técnicos
*   **Certificado Digital**: Archivo `.p12` emitido por una entidad certificadora autorizada.
*   **Librería PHP**: Se recomienda fuertemente usar [robrichards/xmlseclibs](https://github.com/robrichards/xmlseclibs) para la firma XMLDSig.

---

## 2. Flujo de Autenticación
La DGII utiliza autenticación basada en tokens de sesión (`Bearer`).

1.  **Obtener Semilla (Seed)**:
    *   `GET https://ecf.dgii.gov.do/CerteCF/autenticacion/api/semilla`
    *   Retorna un XML con un valor `<semilla>`.
2.  **Firmar Semilla**:
    *   Debes firmar el XML de la semilla usando tu certificado digital (XMLDSig Enveloped).
3.  **Obtener Token**:
    *   `POST https://ecf.dgii.gov.do/CerteCF/autenticacion/api/validacioncertificado`
    *   Body: El XML de la semilla firmado.
    *   Retorna un JSON con el campo `token` y su fecha de expiración (típicamente 60 minutos).

---

## 3. Estructura y Reglas del XML (e-CF)
La DGII es extremadamente estricta con la estructura. Si un campo está fuera de orden según el XSD, el documento será rechazado.

### Reglas de Oro:
*   **Orden de Tags**: Sigue exactamente el orden: `IdDoc` -> `Emisor` -> `Comprador` -> `Totales` -> `Detalles` -> `SubTotales`.
*   **Decimales**: Todos los montos en `<Totales>` y `<Detalles>` deben tener exactamente **2 decimales** (`100.00`).
*   **FechaHoraFirma**: Este campo debe estar contenido dentro del nodo raíz, preferiblemente al final, justo antes de la firma.
*   **Limpieza**: No envíes tags vacíos. Si un campo opcional no tiene valor, omite el tag completo.

---

## 4. Firma Digital (XMLDSig)
El estándar requerido es **XMLDSig Enveloped**.

*   **Canonización**: `http://www.w3.org/TR/2001/REC-xml-c14n-20010315`
*   **Algoritmo de Firma**: RSA-SHA256
*   **Algoritmo de Digest**: SHA256

---

## 5. Diferencias entre ECF y RFCE

| Característica | ECF (e-CF) | RFCE (Resumen) |
| :--- | :--- | :--- |
| **Propósito** | Factura individual comercial. | Resumen diario de facturas B2C (Consumo). |
| **Endpoint** | `/recepcion/api/ecf` | `/recepcion/api/recepcion/recepcionfc` |
| **Seguridad** | Firma digital estándar. | Requiere un `CodigoSeguridadeCF`. |
| **Respuesta** | Retorna un `trackId` para consulta. | Retorna estado inmediato (Aceptado/Rechazado). |

> [!TIP]
> **Código de Seguridad RFCE**: Se genera extrayendo los primeros **6 caracteres** del nodo `<SignatureValue>` del XML de la factura ECF original que estás resumiendo.

---

## 6. Ejemplo Conceptual de Envío (PHP)

```php
<?php
// Ejemplo simplificado usando cURL
$token = "tu_token_bearer_despues_de_autenticar";
$xmlFirmado = "<?xml ... </ECF>"; // Tu factura firmada

$ch = curl_init("https://ecf.dgii.gov.do/CerteCF/recepcion/api/ecf");
curl_setopt($ch, CURLOPT_POST, true);
curl_setopt($ch, CURLOPT_POSTFIELDS, $xmlFirmado);
curl_setopt($ch, CURLOPT_HTTPHEADER, [
    "Authorization: Bearer " . $token,
    "Content-Type: application/xml; charset=utf-8"
]);
curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);

$response = curl_exec($ch);
$httpCode = curl_getinfo($ch, CURLINFO_HTTP_CODE);

if ($httpCode == 200) {
    echo "Éxito. Respuesta: " . $response;
} else {
    echo "Error " . $httpCode . ": " . $response;
}
curl_close($ch);
```
