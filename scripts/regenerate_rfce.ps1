$repo = Split-Path -Parent $PSScriptRoot
$rfceDir = Join-Path $repo 'FacturacionDGII\FacturacionDGII.Api\StoredRFCEs'
$ecfDir = Join-Path $repo 'FacturacionDGII\FacturacionDGII.Api\StoredXMLs'
$cert = Join-Path $repo 'Certificado\20240703-1500447-A5GFP98SJ.p12'
$certPass = 'Wpt2025001phil'
$tempUnsigned = Join-Path $rfceDir '_rfce_unsigned_tmp.xml'
$tempSigned = Join-Path $rfceDir '_rfce_signed_tmp.xml'

function Add-Node {
    param(
        [System.Xml.XmlDocument]$Doc,
        [System.Xml.XmlNode]$Parent,
        [string]$Name,
        [string]$Value
    )

    if ([string]::IsNullOrWhiteSpace($Value)) {
        return $null
    }

    $node = $Doc.CreateElement($Name)
    $node.InnerText = $Value.Trim()
    [void]$Parent.AppendChild($node)
    return $node
}

Get-ChildItem "$rfceDir\*.xml" |
    Where-Object { $_.Name -notlike '_rfce_*' } |
    ForEach-Object {
        $rfcePath = $_.FullName
        [xml]$existingRfce = Get-Content $rfcePath -Raw
        $encf = $existingRfce.RFCE.Encabezado.IdDoc.eNCF
        if ([string]::IsNullOrWhiteSpace($encf)) {
            throw "No eNCF found in $rfcePath"
        }

        $sourcePath = Get-ChildItem "$ecfDir\*${encf}.xml" |
            Select-Object -First 1 -ExpandProperty FullName
        if (-not $sourcePath) {
            throw "No source e-CF found for $encf"
        }

        [xml]$source = Get-Content $sourcePath -Raw
        $ns = New-Object System.Xml.XmlNamespaceManager($source.NameTable)
        $ns.AddNamespace('ds', 'http://www.w3.org/2000/09/xmldsig#')
        $signatureValue = $source.SelectSingleNode('//ds:SignatureValue', $ns).InnerText.Trim()
        $sha = [System.Security.Cryptography.SHA256]::Create()
        $hash = $sha.ComputeHash([System.Text.Encoding]::UTF8.GetBytes($signatureValue))
        $base64 = [Convert]::ToBase64String($hash)
        $normalized = -join ($base64.ToCharArray() | Where-Object { [char]::IsLetterOrDigit($_) })
        $codigo = if ($normalized.Length -ge 6) { $normalized.Substring(0, 6) } else { ([System.BitConverter]::ToString($hash).Replace('-', '')).Substring(0, 6) }

        $encabezado = $source.ECF.Encabezado
        $idDoc = $encabezado.IdDoc
        $emisor = $encabezado.Emisor
        $comprador = $encabezado.Comprador
        $totales = $encabezado.Totales

        $doc = New-Object System.Xml.XmlDocument
        $decl = $doc.CreateXmlDeclaration('1.0', 'utf-8', $null)
        [void]$doc.AppendChild($decl)
        $root = $doc.CreateElement('RFCE')
        [void]$doc.AppendChild($root)

        $enc = $doc.CreateElement('Encabezado')
        [void]$root.AppendChild($enc)
        Add-Node -Doc $doc -Parent $enc -Name 'Version' -Value $encabezado.Version | Out-Null

        $id = $doc.CreateElement('IdDoc')
        [void]$enc.AppendChild($id)
        Add-Node -Doc $doc -Parent $id -Name 'TipoeCF' -Value $idDoc.TipoeCF | Out-Null
        Add-Node -Doc $doc -Parent $id -Name 'eNCF' -Value $idDoc.eNCF | Out-Null
        Add-Node -Doc $doc -Parent $id -Name 'TipoIngresos' -Value $idDoc.TipoIngresos | Out-Null
        Add-Node -Doc $doc -Parent $id -Name 'TipoPago' -Value $idDoc.TipoPago | Out-Null

        $emi = $doc.CreateElement('Emisor')
        [void]$enc.AppendChild($emi)
        Add-Node -Doc $doc -Parent $emi -Name 'RNCEmisor' -Value $emisor.RNCEmisor | Out-Null
        Add-Node -Doc $doc -Parent $emi -Name 'RazonSocialEmisor' -Value $emisor.RazonSocialEmisor | Out-Null
        Add-Node -Doc $doc -Parent $emi -Name 'FechaEmision' -Value $emisor.FechaEmision | Out-Null

        $comp = $doc.CreateElement('Comprador')
        [void]$enc.AppendChild($comp)
        Add-Node -Doc $doc -Parent $comp -Name 'RNCComprador' -Value $comprador.RNCComprador | Out-Null
        Add-Node -Doc $doc -Parent $comp -Name 'IdentificadorExtranjero' -Value $comprador.IdentificadorExtranjero | Out-Null
        Add-Node -Doc $doc -Parent $comp -Name 'RazonSocialComprador' -Value $comprador.RazonSocialComprador | Out-Null

        $tot = $doc.CreateElement('Totales')
        [void]$enc.AppendChild($tot)
        foreach ($field in 'MontoGravadoTotal', 'MontoGravadoI1', 'MontoGravadoI2', 'MontoGravadoI3', 'MontoExento', 'TotalITBIS', 'TotalITBIS1', 'TotalITBIS2', 'TotalITBIS3', 'MontoImpuestoAdicional', 'MontoTotal', 'MontoNoFacturable', 'MontoPeriodo') {
            Add-Node -Doc $doc -Parent $tot -Name $field -Value $totales.$field | Out-Null
        }

        Add-Node -Doc $doc -Parent $enc -Name 'CodigoSeguridadeCF' -Value $codigo | Out-Null

        $settings = New-Object System.Xml.XmlWriterSettings
        $settings.Indent = $true
        $settings.IndentChars = '  '
        $settings.OmitXmlDeclaration = $false
        $settings.Encoding = New-Object System.Text.UTF8Encoding($false)
        $writer = [System.Xml.XmlWriter]::Create($tempUnsigned, $settings)
        $doc.Save($writer)
        $writer.Close()

        dotnet run --project 'FacturacionDGII/FacturacionDGII.Tools/FacturacionDGII.Tools.csproj' -- sign $tempUnsigned $cert $certPass $tempSigned | Out-Host
        Move-Item $tempSigned $rfcePath -Force
        Write-Host "[OK] Regenerado $($_.Name) desde $([System.IO.Path]::GetFileName($sourcePath)) con CodigoSeguridadeCF=$codigo"
    }

if (Test-Path $tempUnsigned) {
    Remove-Item $tempUnsigned -Force
}

if (Test-Path $tempSigned) {
    Remove-Item $tempSigned -Force
}
