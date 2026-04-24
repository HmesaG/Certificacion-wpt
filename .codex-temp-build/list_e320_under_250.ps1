Get-ChildItem FacturacionDGII\FacturacionDGII.Api\StoredXMLs -Filter '*E320*.xml' | ForEach-Object {
  try {
    [xml]$doc = Get-Content $_.FullName
    $encf = [string]$doc.ECF.Encabezado.IdDoc.eNCF
    $montoText = [string]$doc.ECF.Encabezado.Totales.MontoTotal
    if (-not [string]::IsNullOrWhiteSpace($montoText)) {
      $monto = [decimal]::Parse($montoText, [Globalization.CultureInfo]::InvariantCulture)
      if ($monto -lt 250000) { Write-Output ($encf + '|' + $montoText) }
    }
  } catch {}
}
