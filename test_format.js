function formatXml(xml) {
    let PADDING = '    '; // 4 spaces
    let reg = /(>)(<)(\/*)/g;
    let pad = 0;
    xml = xml.replace(reg, '$1\r\n$2$3');
    let formatted = '';
    let lines = xml.split('\r\n');
    lines.forEach(line => {
        let indent = 0;
        if (line.match(/.+<\/\w[^>]*>$/)) {
            indent = 0;
        } else if (line.match(/^<\/\w/)) {
            if (pad !== 0) pad -= 1;
        } else if (line.match(/^<\w[^>]*[^\/]>.*$/)) {
            indent = 1;
        } else {
            indent = 0;
        }

        formatted += PADDING.repeat(pad) + line + '\r\n';
        pad += indent;
    });
    return formatted.trim();
}

const input = '<?xml version="1.0" ?><ECF><Encabezado><Totales><MontoGravadoTotal>1087.80</MontoGravadoTotal><MontoGravadoI1>657.63</MontoGravadoI1><MontoGravadoI2>430.17</MontoGravadoI2><MontoExento>230.00</MontoExento><ITBIS1>18</ITBIS1><ITBIS2>16</ITBIS2><TotalITBIS>187.20</TotalITBIS><TotalITBIS1>118.37</TotalITBIS1><TotalITBIS2>68.83</TotalITBIS2><MontoTotal>1505.00</MontoTotal></Totales></Encabezado></ECF>';
console.log(formatXml(input));
