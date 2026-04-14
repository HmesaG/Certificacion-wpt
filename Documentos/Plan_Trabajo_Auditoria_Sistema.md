# Plan de Trabajo Derivado de la Auditoria del Sistema

Fecha: 2026-03-20

## Objetivo

Convertir los hallazgos de la auditoria en un plan de trabajo priorizado para fortalecer el sistema en seguridad, trazabilidad, estabilidad operativa y mantenibilidad, sin afectar la continuidad de los procesos de e-CF y RFCE.

## Resumen Ejecutivo

La auditoria muestra que el sistema ya resuelve procesos clave de negocio, pero tiene riesgos importantes en cuatro frentes:

1. Seguridad de acceso al API y a operaciones criticas.
2. Manejo de secretos y configuraciones sensibles.
3. Trazabilidad real de los documentos enviados a DGII.
4. Robustez operativa del monitoreo, logs y pruebas.

La recomendacion es ejecutar el trabajo en 4 fases, atacando primero lo critico y luego la estabilidad estructural.

## Prioridades

### Prioridad 1. Riesgo Critico

- Proteger el API con autenticacion y autorizacion real.
- Eliminar secretos en texto plano del repositorio.
- Restringir o deshabilitar operaciones destructivas expuestas por API.

### Prioridad 2. Riesgo Alto

- Asegurar trazabilidad entre XML almacenado y XML realmente enviado.
- Fortalecer el modelo de logs e historial de envios.
- Modelar mejor el ciclo de vida de RFCE.

### Prioridad 3. Riesgo Medio

- Reducir dependencias del entorno local y rutas rigidas.
- Endurecer el polling y mejorar el manejo de estados.
- Mejorar la estrategia de pruebas automatizadas.

### Prioridad 4. Mejora Continua

- Mejoras de observabilidad.
- Mejoras de soporte operativo.
- Mejoras de despliegue y configuracion.

## Fase 1. Contencion Inmediata

Duracion sugerida: 1 a 3 dias

### Objetivo

Reducir el riesgo operativo mas grave sin entrar aun en refactor profundo.

### Tareas

1. Implementar autenticacion para el API.
2. Aplicar autorizacion por rol o por politica a endpoints sensibles.
3. Proteger estos flujos como minimo:
   - subir Excel
   - enviar e-CF
   - enviar RFCE
   - borrar documentos
   - descargar XML
4. Sacar `CertificatePassword` y datos sensibles de archivos versionados.
5. Migrar secretos a variables de entorno o almacen seguro.
6. Deshabilitar temporalmente o blindar el endpoint de borrado total.
7. Registrar acceso a endpoints criticos.

### Entregables

- API protegido con autenticacion.
- Secretos fuera del repositorio.
- Endpoint destructivo restringido.
- Documento corto de configuracion segura por ambiente.

### Criterio de salida

Ninguna persona sin credenciales validas puede subir, enviar o borrar informacion.

## Fase 2. Trazabilidad y Consistencia Documental

Duracion sugerida: 3 a 5 dias

### Objetivo

Garantizar que el documento almacenado, el documento enviado y la evidencia operativa se puedan relacionar sin ambiguedad.

### Tareas

1. Revisar el flujo de firmado y re-firmado.
2. Definir una politica unica:
   - firmar una sola vez y enviar el mismo XML
   - o almacenar tambien el XML final realmente enviado
3. Marcar explicitamente en base de datos o logs:
   - fecha de envio
   - hash del XML enviado
   - nombre final del archivo enviado
   - endpoint usado
   - respuesta DGII
4. Persistir el estado de RFCE en una estructura durable, no solo en log de archivo.
5. Unificar la lectura de historial para e-CF y RFCE.
6. Corregir la consulta de logs limitados para devolver los registros mas recientes.

### Entregables

- Politica de firmado definida.
- Trazabilidad completa de documento enviado.
- Historial confiable para RFCE.
- Vista de logs consistente.

### Criterio de salida

Se puede responder con evidencia exacta: que archivo se envio, cuando se envio, con que estado y con que respuesta de DGII.

## Fase 3. Estabilidad Operativa

Duracion sugerida: 4 a 7 dias

### Objetivo

Reducir errores operativos silenciosos y dependencia del entorno local.

### Tareas

1. Centralizar rutas fisicas y evitar depender de `Directory.GetCurrentDirectory()`.
2. Definir rutas base por configuracion.
3. Sanear nombres de archivo y validar entradas.
4. Revisar el `BackgroundService` de polling:
   - manejo correcto de cancelacion
   - evitar ruido de logs
   - evitar duplicacion innecesaria de eventos
5. Revisar reintentos, pausas y control de concurrencia en envios masivos.
6. Estandarizar respuestas y errores de integracion DGII.
7. Asegurar disposicion correcta de recursos de red y archivos.

### Entregables

- Configuracion de storage desacoplada del entorno.
- Polling mas estable y menos ruidoso.
- Flujo de envio mas robusto.

### Criterio de salida

El sistema puede reiniciarse, moverse de entorno o procesar lotes sin perder consistencia operativa.

## Fase 4. Calidad, Pruebas y Soporte

Duracion sugerida: 4 a 6 dias

### Objetivo

Elevar la confianza de cambios futuros y facilitar mantenimiento.

### Tareas

1. Separar pruebas unitarias de pruebas de integracion.
2. Eliminar dependencias de archivos locales fragiles en tests.
3. Mover certificados y Excel de prueba a fixtures controlados o mocks.
4. Crear pruebas de regresion para:
   - generacion XML
   - firmado
   - envio e-CF
   - envio RFCE
   - polling de estados
   - orden de grilla y reglas operativas claves
5. Agregar validaciones de contrato para respuestas DGII.
6. Crear checklist operativo de soporte:
   - como reenviar
   - como identificar duplicados
   - como validar RFCE contra E32
   - como interpretar logs

### Entregables

- Suite de pruebas mas estable.
- Fixtures controlados.
- Checklist de soporte.
- Base para CI mas confiable.

### Criterio de salida

Los cambios relevantes del sistema pueden validarse automaticamente con confianza razonable.

## Orden Recomendado de Ejecucion

1. Seguridad de acceso y secretos.
2. Borrado total y endurecimiento de endpoints criticos.
3. Trazabilidad documental y politica de firmado.
4. Persistencia real de estado RFCE.
5. Correccion del modelo de logs.
6. Estabilidad del polling y del storage.
7. Fortalecimiento de pruebas y soporte operativo.

## Dependencias y Riesgos

### Dependencias

- Acceso a variables de entorno o mecanismo seguro de secretos.
- Decision tecnica sobre la politica final de firmado y re-firmado.
- Definicion de roles de acceso para operaciones administrativas.

### Riesgos

- Si se protege el API sin plan de acceso, se puede interrumpir la operacion del panel.
- Si se cambia el flujo de firma sin estrategia de transicion, se puede afectar compatibilidad con DGII.
- Si no se modela RFCE en persistencia, seguira existiendo trazabilidad parcial.

## Recomendacion de Implementacion por Sprint

### Sprint 1

- Autenticacion y autorizacion.
- Secretos fuera del repo.
- Blindaje del endpoint de borrado.

### Sprint 2

- Politica de firmado.
- Trazabilidad completa del XML enviado.
- Correccion del historial de logs.

### Sprint 3

- Persistencia de RFCE.
- Estabilidad del polling.
- Endurecimiento de rutas y archivos.

### Sprint 4

- Suite de pruebas fortalecida.
- Checklist operativo.
- Mejoras de observabilidad.

## Indicadores de Exito

- Cero endpoints criticos accesibles sin autenticacion.
- Cero secretos productivos en archivos versionados.
- 100 por ciento de envios con trazabilidad verificable.
- Historial RFCE visible y durable.
- Reduccion de incidencias por entorno y por reprocesos manuales.

## Conclusion

El sistema ya tiene una base funcional importante, pero necesita una etapa de endurecimiento tecnico para ser mas seguro, auditado y sostenible. La mejor estrategia no es rehacerlo, sino consolidarlo por fases, empezando por seguridad y trazabilidad.
