# Instrucciones de Resguardo del Proyecto

## Estado del Proyecto

Este proyecto se considera **completo, funcional y validado** para el flujo actual de certificacion DGII.

Todo agente, asistente o colaborador automatizado que trabaje en este repositorio debe leer este archivo antes de proponer o aplicar cambios.

## Regla Principal

No modificar el flujo de generacion, almacenamiento, visualizacion, firma, envio ni seguimiento de **ECF** y **RFCE** sin autorizacion explicita del usuario.

## Alcance Protegido

Se considera protegido todo lo relacionado con:

- Separacion de secciones **ECF** y **RFCE**
- Envio normal de **ECF** por su endpoint correspondiente
- Envio de **RFCE** solo desde su seccion y con su flujo dedicado
- Carpetas de almacenamiento separadas:
  - `FacturacionDGII/FacturacionDGII.Api/StoredXMLs`
  - `FacturacionDGII/FacturacionDGII.Api/StoredRFCEs`
- Logica de UI en:
  - `FacturacionDGII/FacturacionDGII.Api/wwwroot/index.html`
- Logica de backend en:
  - `FacturacionDGII/FacturacionDGII.Api/Controllers/FacturacionController.cs`
  - `FacturacionDGII/FacturacionDGII.Api/BackgroundServices/EcfPollingBackgroundService.cs`
  - `FacturacionDGII/FacturacionDGII.Infrastructure/Services/ECFService.cs`
- Configuracion DGII en:
  - `FacturacionDGII/FacturacionDGII.Api/appsettings.json`

## Reglas Especificas

- No volver a mezclar documentos ECF con RFCE por listas manuales de NCF.
- No cambiar botones, etiquetas, estados ni decisiones de envio de ECF para que redirijan a RFCE automaticamente.
- No introducir reglas heuristicas que desvien documentos del panel ECF al flujo RFCE.
- No cambiar endpoints DGII sin validacion documental o autorizacion explicita del usuario.
- No reintroducir el estado artificial `ResumenB2C` como estado operativo del panel ECF.
- Si DGII rechaza un ECF indicando que debe ir por resumen B2C, ese mensaje debe mostrarse como informacion, pero no debe alterar la separacion de flujos.

## Procedimiento Seguro Antes de Cambiar Algo

Antes de modificar cualquier parte del flujo protegido:

1. Confirmar con el usuario que desea cambiar un proceso ya estabilizado.
2. Explicar claramente el riesgo funcional.
3. Identificar si el cambio afecta ECF, RFCE, UI, almacenamiento, polling o endpoints.
4. Evitar cambios amplios si el usuario no los pidio.

## Clausula Operativa para Incidencias de Simulacion

Todo error, ajuste, incidencia o correccion reportado por el usuario respecto al flujo de simulacion debera trabajarse exclusivamente sobre el archivo Excel vinculado a la pagina `FacturacionDGII/FacturacionDGII.Api/wwwroot/simulacion-ecf.html`, siempre que la naturaleza del caso lo permita y que el usuario no indique expresamente otro componente.

Antes de ejecutar cualquier accion relacionada con la simulacion, incluyendo correcciones, modificaciones, regeneracion, limpieza, incremento, carga o envio, el agente debera presentar un informe previo breve y claro que incluya:

1. El error reportado.
2. El impacto esperado.
3. El archivo, hoja, fila, columna o dato del Excel que sera intervenido.
4. Las acciones exactas que se propone ejecutar.
5. Los posibles riesgos, efectos secundarios o alcance del cambio.

Despues de presentar ese informe, el agente no debera ejecutar ninguna accion hasta recibir autorizacion expresa del usuario.

Sin esa confirmacion explicita, el agente solo podra analizar, diagnosticar, describir y preparar el plan de trabajo, pero no aplicar cambios ni disparar procesos.

Si el caso pudiera afectar componentes fuera del Excel, el agente debera indicarlo expresamente en el informe previo y esperar igualmente la autorizacion del usuario antes de continuar.

## Directiva para Agentes

Si la tarea del usuario no exige tocar este flujo, no lo modifiques.

Si la tarea parece implicar este flujo pero no es totalmente clara, detenerse y pedir confirmacion antes de editar.

## Nota Final

Este proyecto representa un avance importante y estable. La prioridad es **preservar su funcionamiento**.
