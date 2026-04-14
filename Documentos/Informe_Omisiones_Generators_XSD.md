# Informe de omisiones en `generators/` frente a los XSD

Fecha: 20 de marzo de 2026

## Objetivo

Documentar que archivos de la carpeta `generators/` estan omitiendo datos al generar XML y por que, tomando como referencia los XSD locales de la carpeta `XSD/`.

## Hallazgo principal

La omision estructural mas grande no viene de un solo generador puntual, sino del diseno base en `generators/ecf_base.py`.

Ese archivo construye una version minima de:

- `IdDoc`
- `Emisor`
- `Comprador`
- `Totales`
- `DetallesItems`

pero deja fuera multiples nodos que los XSD si soportan o esperan para varios tipos de e-CF.

Como varios generadores heredan esa base y no sobreescriben esas secciones, terminan generando XMLs recortados respecto al Excel y respecto al XSD.

## Omisiones detectadas por archivo

### 1. `generators/ecf_base.py`

Archivo con mayor impacto.

Omisiones identificadas:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `InformacionesAdicionales`
- `Transporte`
- `ImpuestosAdicionales` dentro de `Totales`
- `TablaSubcantidad`
- `TablaImpuestoAdicional`
- `OtraMonedaDetalle`
- bloques adicionales de item como codigos, descuentos y recargos desglosados, otra moneda y paginacion

Motivo:

- la clase base solo implementa una estructura minima comun
- los XSD de varios tipos contemplan nodos opcionales o de uso esperado que aqui no se generan
- cualquier generador que dependa de esta base sin extenderla hereda esas omisiones

## Generadores que omiten datos por depender de la base

### 2. `generators/ecf_32.py`

Omisiones:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `InformacionesAdicionales`
- `Transporte`
- `TablaSubcantidad`
- `TablaImpuestoAdicional`
- `OtraMonedaDetalle`

Motivo:

- solo personaliza `IdDoc`
- el resto del XML queda delegado a `ecf_base.py`
- el XSD `e-CF 32 v.1.0.xsd` si admite esos bloques

### 3. `generators/ecf_33.py`

Omisiones:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `InformacionesAdicionales`
- `Transporte`
- `TablaSubcantidad`
- `TablaImpuestoAdicional`
- `OtraMonedaDetalle`

Motivo:

- agrega `InformacionReferencia`, pero mantiene `Emisor`, `Comprador`, `Totales` e `Items` desde la base
- el XSD `e-CF 33 v.1.0.xsd` contempla esos nodos y no se construyen

### 4. `generators/ecf_34.py`

Omisiones:

- `TablaTelefonoEmisor`
- `InformacionesAdicionales`
- `Transporte`
- `TablaSubcantidad`
- `TablaImpuestoAdicional`
- `OtraMonedaDetalle`
- otras partes opcionales soportadas por el XSD

Motivo:

- igual que `ecf_33.py`, solo personaliza `IdDoc` y `InformacionReferencia`
- el resto sigue dependiendo de la base

### 5. `generators/ecf_31.py`

Omisiones:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `InformacionesAdicionales`
- `Transporte`
- `TablaSubcantidad`
- `TablaImpuestoAdicional`
- `OtraMonedaDetalle`

Motivo:

- tiene implementacion parcial del orden de `IdDoc` y de `Item`
- el propio archivo comenta `TablaFormasPago` como opcional, pero no contiene la logica para construirla
- el XSD `e-CF 31 v.1.0.xsd` si soporta esos bloques

### 6. `generators/ecf_41.py`

Omisiones:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `OtraMonedaDetalle`
- otras secciones opcionales del detalle soportadas por el XSD

Motivo:

- agrega `Retencion`, que si es relevante para este tipo
- pero sigue dejando fuera otros nodos por usar la base en el resto
- el XSD `e-CF 41 v.1.0.xsd` contempla esos bloques

### 7. `generators/ecf_43.py`

Omisiones:

- `TablaTelefonoEmisor`
- `OtraMonedaDetalle`

Motivo:

- este archivo es mas especifico y mas corto
- la omision aqui no es tan amplia como en otros tipos
- la seccion `Comprador` no se considera omision en este analisis porque el archivo la anula explicitamente y responde a la estructura del tipo
- el XSD `e-CF 43 v.1.0.xsd` si soporta `TablaTelefonoEmisor` y `OtraMonedaDetalle`

### 8. `generators/ecf_44.py`

Omisiones:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `InformacionesAdicionales`
- `Transporte`
- `TablaImpuestoAdicional`
- `OtraMonedaDetalle`

Motivo:

- solo personaliza `IdDoc`
- el resto queda en la base
- el XSD `e-CF 44 v.1.0.xsd` contempla esos nodos

### 9. `generators/ecf_46.py`

Omisiones:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `InformacionesAdicionales`
- `Transporte`
- `OtraMonedaDetalle`

Motivo:

- mejora `Emisor` y `Comprador`, pero no implementa esas secciones
- el XSD `e-CF 46 v.1.0.xsd` si las contempla

### 10. `generators/ecf_47.py`

Omisiones:

- `TablaFormasPago`
- `TablaTelefonoEmisor`
- `Transporte`
- `OtraMonedaDetalle` y bloques relacionados segun el dataset

Motivo:

- agrega `Retencion`, pero omite otros nodos del encabezado y detalle
- el XSD `e-CF 47 v.1.0.xsd` si los contempla

## Generador ya corregido durante esta revision

### 11. `generators/ecf_45.py`

Estado anterior:

- omitia `TablaFormasPago`
- omitia `TablaTelefonoEmisor`
- omitia `InformacionesAdicionales`
- omitia `Transporte`
- omitia `ImpuestosAdicionales`
- omitia `TablaSubcantidad`
- omitia `TablaImpuestoAdicional`
- omitia `OtraMonedaDetalle`

Estado actual:

- ya fue extendido para generar esos bloques desde el Excel
- se detecto y corrigio tambien un problema de generacion de items fantasma

Nota:

- este archivo debe tomarse como referencia para completar otros generadores que aun siguen recortando datos

## Archivo que no aparece como fuente principal del problema

### 12. `generators/rfce_32.py`

Observacion:

- no fue la fuente principal de las omisiones observadas en `E450000000007`
- de hecho, implementa algunos bloques que faltan en varios `ecf_*.py`, como `TablaFormasPago` e `ImpuestosAdicionales`

## Archivo documental desactualizado

### 13. `generators/README.md`

Hallazgo:

- no omite datos del XML
- pero si presenta informacion desactualizada sobre el estado de implementacion de varios generadores

Riesgo:

- puede inducir a pensar que ciertos tipos estan pendientes cuando en realidad existen archivos implementados, aunque incompletos

## Lista consolidada de archivos con omision de datos

Archivos con omisiones claras frente a los XSD:

- `generators/ecf_base.py`
- `generators/ecf_31.py`
- `generators/ecf_32.py`
- `generators/ecf_33.py`
- `generators/ecf_34.py`
- `generators/ecf_41.py`
- `generators/ecf_43.py`
- `generators/ecf_44.py`
- `generators/ecf_46.py`
- `generators/ecf_47.py`

Archivo que tenia una omision importante y ya fue corregido:

- `generators/ecf_45.py`

Archivo documental desactualizado:

- `generators/README.md`

## Prioridad sugerida de correccion

Prioridad alta:

- `generators/ecf_base.py`
- `generators/ecf_31.py`
- `generators/ecf_32.py`
- `generators/ecf_45.py` como patron de referencia ya corregido

Prioridad media:

- `generators/ecf_33.py`
- `generators/ecf_34.py`
- `generators/ecf_44.py`
- `generators/ecf_46.py`
- `generators/ecf_47.py`

Prioridad puntual:

- `generators/ecf_41.py`
- `generators/ecf_43.py`
- `generators/README.md`

## Conclusion

La carpeta `generators/` no esta fallando por un unico archivo aislado, sino por una combinacion de:

- una base demasiado minima para tipos que requieren mas riqueza estructural
- generadores especificos que solo corrigen `IdDoc` o un bloque puntual
- ausencia de implementacion de nodos opcionales o esperados por los XSD

El caso `E450000000007` permitio identificar este patron con claridad en `ecf_45.py`, pero el problema es mas amplio y afecta a otros tipos.
