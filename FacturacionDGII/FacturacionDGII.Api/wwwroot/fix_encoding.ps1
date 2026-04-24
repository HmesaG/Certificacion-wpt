
$files = @(
    "e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\wwwroot\empresas.html",
    "e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\wwwroot\simulacion-ecf.html",
    "e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\wwwroot\aprobaciones-comerciales.html",
    "e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\wwwroot\comprobantes-ecf.html",
    "e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\wwwroot\dashboard.html",
    "e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\FacturacionDGII\FacturacionDGII.Api\wwwroot\instructivo-operativo.html"
)

foreach ($f in $files) {
    if (Test-Path $f) {
        # Read as UTF-8 (or let PS guess, which usually works if it has meta tag)
        # Then write back as UTF-8 without BOM
        $content = [System.IO.File]::ReadAllText($f)
        $utf8NoBOM = New-Object System.Text.UTF8Encoding $false
        [System.IO.File]::WriteAllText($f, $content, $utf8NoBOM)
        Write-Output "Converted: $f"
    } else {
        Write-Warning "File not found: $f"
    }
}
