@echo off
REM ============================================================
REM Script unificado para generar, firmar y validar XMLs para DGII
REM ============================================================

echo ============================================================
echo DGII Certification - Generar, Firmar y Validar XMLs
echo ============================================================
echo.

REM Paso 1: Generar XMLs
echo [PASO 1/3] Generando XMLs...
echo ============================================================
python generate_modular.py
if errorlevel 1 (
    echo.
    echo [ERROR] Falló la generación de XMLs
    pause
    exit /b 1
)
echo.

REM Paso 2: Firmar y Validar XMLs
echo [PASO 2/3] Firmando y validando XMLs...
echo ============================================================
python firmar_y_validar_todos.py
if errorlevel 1 (
    echo.
    echo [ERROR] Algunos XMLs fallaron en la firma o validación
    echo.
    echo ============================================================
    echo RESUMEN:
    echo - XMLs generados: Exitoso
    echo - Firma/Validación: Con errores (revisar logs)
    echo ============================================================
    pause
    exit /b 1
)
echo.

echo ============================================================
echo [EXITO] Proceso completado exitosamente
echo ============================================================
echo.
echo Los XMLs firmados y validados están en: GeneratedXMLs/
echo Archivos: *_signed.xml
echo.

pause
