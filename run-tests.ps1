# run-tests.ps1 - Ejecutar Tests Unitarios DGII
# ================================================
# Uso: .\run-tests.ps1
# ================================================

$ErrorActionPreference = "Stop"

Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  TESTS UNITARIOS - DGII CERTIFICATION" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# Cambiar al directorio del script
Set-Location -Path $PSScriptRoot

# [1/3] Build del proyecto
Write-Host "[1/3] Build del proyecto..." -ForegroundColor Yellow
Write-Host ""

dotnet build FacturacionDGII/FacturacionDGII.sln --configuration Release --verbosity quiet

if ($LASTEXITCODE -ne 0) {
    Write-Host ""
    Write-Host "[ERROR] Build fallido!" -ForegroundColor Red
    Write-Host "Verifica que no haya errores de compilación." -ForegroundColor Yellow
    exit 1
}

Write-Host "[OK] Build completado" -ForegroundColor Green
Write-Host ""

# [2/3] Ejecutar tests
Write-Host "[2/3] Ejecutando tests..." -ForegroundColor Yellow
Write-Host ""

dotnet test FacturacionDGII/FacturacionDGII.Tests `
    --configuration Release `
    --verbosity normal `
    --logger "console;verbosity=detailed"

$testExitCode = $LASTEXITCODE

Write-Host ""

# [3/3] Resultados
Write-Host "[3/3] Resultados" -ForegroundColor Yellow
Write-Host "========================================" -ForegroundColor Cyan

if ($testExitCode -ne 0) {
    Write-Host ""
    Write-Host "[ERROR] Algunos tests fallaron!" -ForegroundColor Red
    Write-Host ""
    Write-Host "Revisa los errores arriba y corrige los tests." -ForegroundColor Yellow
    Write-Host ""
    exit 1
}

Write-Host ""
Write-Host "[OK] Todos los tests pasaron exitosamente!" -ForegroundColor Green
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  LISTO PARA CONTINUAR" -ForegroundColor Green
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""
