using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Threading.Tasks;
using ClosedXML.Excel;
using FacturacionDGII.Core.Interfaces;
using FacturacionDGII.Core.Models.ECF;

namespace FacturacionDGII.Infrastructure.Services
{
    public class ExcelMappingService : IExcelMappingService
    {
        public Task<List<EcfBase>> MapExcelToEcfs(string excelPath)
        {
            var ecfList = new List<EcfBase>();
            using (var workbook = new XLWorkbook(excelPath))
            {
                var worksheet = workbook.Worksheets.FirstOrDefault(ws =>
                    ws.Name.Equals("ECF", StringComparison.OrdinalIgnoreCase))
                    ?? workbook.Worksheet(1);
                var rows = worksheet.RowsUsed().ToList();
                
                if (!rows.Any()) return Task.FromResult(ecfList);

                var headerRow = rows.First();
                var colMap = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
                foreach (var cell in headerRow.Cells())
                {
                    string header = cell.GetString().Trim();
                    if (!string.IsNullOrEmpty(header) && !colMap.ContainsKey(header))
                    {
                        colMap[header] = cell.Address.ColumnNumber;
                    }
                }

                var dataRows = rows.Skip(1);
                foreach (var row in dataRows)
                {
                    if (!RowHasData(row, colMap))
                    {
                        continue;
                    }

                    string tipoEcf = GetVal(row, colMap, "TipoeCF") ?? GetVal(row, colMap, "TipoEcf") ?? "31";
                    string encf = GetVal(row, colMap, "eNCF") ?? GetVal(row, colMap, "ENCF");
                    string rncEmisor = GetVal(row, colMap, "RNCEmisor");

                    if (string.IsNullOrWhiteSpace(encf) || string.IsNullOrWhiteSpace(rncEmisor))
                    {
                        continue;
                    }

                    var ecf = EcfFactory.Create(tipoEcf);
                    PopulateCommonFields(ecf, row, colMap, tipoEcf);
                    PopulateItems(ecf, row, colMap, tipoEcf);
                    NormalizeCalculatedTotals(ecf);
                    ecfList.Add(ecf);
                }
            }
            return Task.FromResult(ecfList);
        }

        private static void PopulateCommonFields(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap, string tipoEcf)
        {
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.TipoeCF", tipoEcf);
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.eNCF", GetVal(row, colMap, "eNCF") ?? GetVal(row, colMap, "ENCF"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.FechaVencimientoSecuencia", GetVal(row, colMap, "FechaVencimientoSecuencia"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.IndicadorEnvioDiferido", GetVal(row, colMap, "IndicadorEnvioDiferido"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.IndicadorMontoGravado", GetVal(row, colMap, "IndicadorMontoGravado"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.IndicadorServicioTodoIncluido", GetVal(row, colMap, "IndicadorServicioTodoIncluido"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.TipoIngresos", GetVal(row, colMap, "TipoIngresos"));
            // DGII valida TipoPago contra el catálogo del documento. Si la hoja no lo trae,
            // no lo forzamos para evitar enviar un valor que el dataset no reconoce.
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.TipoPago", GetVal(row, colMap, "TipoPago"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.FechaLimitePago", GetVal(row, colMap, "FechaLimitePago"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.TerminoPago", GetVal(row, colMap, "TerminoPago"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.TipoCuentaPago", GetVal(row, colMap, "TipoCuentaPago"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.NumeroCuentaPago", GetVal(row, colMap, "NumeroCuentaPago"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.BancoPago", GetVal(row, colMap, "BancoPago"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.FechaDesde", GetVal(row, colMap, "FechaDesde"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.FechaHasta", GetVal(row, colMap, "FechaHasta"));
            SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.TotalPaginas", GetVal(row, colMap, "TotalPaginas"));

            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.RNCEmisor", GetVal(row, colMap, "RNCEmisor"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.RazonSocialEmisor", GetVal(row, colMap, "RazonSocialEmisor"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.NombreComercial", GetVal(row, colMap, "NombreComercial"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.Sucursal", GetVal(row, colMap, "Sucursal"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.DireccionEmisor", GetVal(row, colMap, "DireccionEmisor"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.Municipio", GetVal(row, colMap, "Municipio"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.Provincia", GetVal(row, colMap, "Provincia"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.CorreoEmisor", GetVal(row, colMap, "CorreoEmisor"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.WebSite", GetVal(row, colMap, "WebSite"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.ActividadEconomica", GetVal(row, colMap, "ActividadEconomica"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.CodigoVendedor", GetVal(row, colMap, "CodigoVendedor"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.NumeroFacturaInterna", GetVal(row, colMap, "NumeroFacturaInterna"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.NumeroPedidoInterno", GetVal(row, colMap, "NumeroPedidoInterno"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.ZonaVenta", GetVal(row, colMap, "ZonaVenta"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.RutaVenta", GetVal(row, colMap, "RutaVenta"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.InformacionAdicionalEmisor", GetVal(row, colMap, "InformacionAdicionalEmisor"));
            SetNestedValueIfPresent(ecf, "Encabezado.Emisor.FechaEmision", GetVal(row, colMap, "FechaEmision") ?? DateTime.Now.ToString("dd-MM-yyyy"));

            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.RNCComprador", GetVal(row, colMap, "RNCComprador"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.IdentificadorExtranjero", GetVal(row, colMap, "IdentificadorExtranjero"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.RazonSocialComprador", GetVal(row, colMap, "RazonSocialComprador"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.ContactoComprador", GetVal(row, colMap, "ContactoComprador"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.CorreoComprador", GetVal(row, colMap, "CorreoComprador") ?? GetVal(row, colMap, "Correo"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.DireccionComprador", GetVal(row, colMap, "DireccionComprador"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.MunicipioComprador", GetVal(row, colMap, "MunicipioComprador"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.ProvinciaComprador", GetVal(row, colMap, "ProvinciaComprador"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.FechaEntrega", GetVal(row, colMap, "FechaEntrega"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.ContactoEntrega", GetVal(row, colMap, "ContactoEntrega"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.DireccionEntrega", GetVal(row, colMap, "DireccionEntrega"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.TelefonoAdicional", GetVal(row, colMap, "TelefonoAdicional"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.FechaOrdenCompra", GetVal(row, colMap, "FechaOrdenCompra"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.NumeroOrdenCompra", GetVal(row, colMap, "NumeroOrdenCompra"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.CodigoInternoComprador", GetVal(row, colMap, "CodigoInternoComprador"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.ResponsablePago", GetVal(row, colMap, "ResponsablePago"));
            SetNestedValueIfPresent(ecf, "Encabezado.Comprador.InformacionAdicionalComprador", GetVal(row, colMap, "InformacionAdicionalComprador"));

            PopulateInformacionReferencia(ecf, row, colMap);

            if (ecf is Ecf34)
            {
                // DGII exige este indicador en e-CF 34.
                SetNestedValueIfPresent(ecf, "Encabezado.IdDoc.IndicadorNotaCredito", GetVal(row, colMap, "IndicadorNotaCredito") ?? "0");
            }

            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoGravadoTotal", GetVal(row, colMap, "MontoGravadoTotal"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoGravadoI1", GetVal(row, colMap, "MontoGravadoI1"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoGravadoI2", GetVal(row, colMap, "MontoGravadoI2"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoGravadoI3", GetVal(row, colMap, "MontoGravadoI3"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoExento", GetVal(row, colMap, "MontoExento"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.ITBIS1", GetVal(row, colMap, "ITBIS1"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.ITBIS2", GetVal(row, colMap, "ITBIS2"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.ITBIS3", GetVal(row, colMap, "ITBIS3"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalITBIS", GetVal(row, colMap, "TotalITBIS"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalITBIS1", GetVal(row, colMap, "TotalITBIS1"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalITBIS2", GetVal(row, colMap, "TotalITBIS2"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalITBIS3", GetVal(row, colMap, "TotalITBIS3"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoImpuestoAdicional", GetVal(row, colMap, "MontoImpuestoAdicional"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoTotal", GetVal(row, colMap, "MontoTotal"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoNoFacturable", GetVal(row, colMap, "MontoNoFacturable"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoPeriodo", GetVal(row, colMap, "MontoPeriodo"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.SaldoAnterior", GetVal(row, colMap, "SaldoAnterior"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.MontoAvancePago", GetVal(row, colMap, "MontoAvancePago"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.ValorPagar", GetVal(row, colMap, "ValorPagar"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalITBISRetenido", GetVal(row, colMap, "TotalITBISRetenido"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalISRRetencion", GetVal(row, colMap, "TotalISRRetencion"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalITBISPercepcion", GetVal(row, colMap, "TotalITBISPercepcion"));
            SetNestedValueIfPresent(ecf, "Encabezado.Totales.TotalISRPercepcion", GetVal(row, colMap, "TotalISRPercepcion"));

            PopulateHeaderAdditionalTaxes(ecf, row, colMap);
            PopulatePaymentTable(ecf, row, colMap);
            PopulatePhoneTable(ecf, row, colMap);
            PopulateAdditionalInfo(ecf, row, colMap);
            PopulateTransport(ecf, row, colMap);
        }

        private static void NormalizeCalculatedTotals(EcfBase ecf)
        {
            var encabezadoProperty = ecf.GetType().GetProperty("Encabezado", BindingFlags.Public | BindingFlags.Instance);
            var encabezado = encabezadoProperty?.GetValue(ecf);
            var totalesProperty = encabezado?.GetType().GetProperty("Totales", BindingFlags.Public | BindingFlags.Instance);
            var totales = totalesProperty?.GetValue(encabezado);
            if (totales == null)
            {
                return;
            }

            NormalizeIvaTotal(totales, "MontoGravadoI1", "ITBIS1", "TotalITBIS1");
            NormalizeIvaTotal(totales, "MontoGravadoI2", "ITBIS2", "TotalITBIS2");
            NormalizeIvaTotal(totales, "MontoGravadoI3", "ITBIS3", "TotalITBIS3");

            var totalItbis = ecf is Ecf41
                ? ComputeTruncatedIvaTotal(totales)
                : SumDecimalProperties(totales, "TotalITBIS1", "TotalITBIS2", "TotalITBIS3");

            if (ecf is Ecf45)
            {
                // e-CF 45 puede traer un TotalITBIS global distinto al subtotal del tramo 1
                // por la forma en que DGII valida el encabezado. Se preserva el valor del Excel
                // para el total y sólo se normalizan los subtotales por fórmula.
                return;
            }

            if (ecf is Ecf34)
            {
                if (HasAnyDecimalValue(totales,
                    "MontoGravadoI1",
                    "MontoGravadoI2",
                    "MontoGravadoI3",
                    "ITBIS1",
                    "ITBIS2",
                    "ITBIS3",
                    "TotalITBIS",
                    "TotalITBIS1",
                    "TotalITBIS2",
                    "TotalITBIS3"))
                {
                    SetStringPropertyIfMissing(totales, "TotalITBIS", FormatDecimal(totalItbis));
                }
            }
            else
            {
                SetStringPropertyIfMissing(totales, "TotalITBIS", FormatDecimal(totalItbis));
            }
        }

        private static void NormalizeIvaTotal(object totales, string baseProperty, string rateProperty, string totalProperty)
        {
            if (GetDecimalProperty(totales, totalProperty).HasValue)
            {
                return;
            }

            var baseValue = GetDecimalProperty(totales, baseProperty);
            var rateValue = GetDecimalProperty(totales, rateProperty);
            if (!baseValue.HasValue || !rateValue.HasValue)
            {
                return;
            }

            var normalizedRate = rateValue.Value > 1m ? rateValue.Value / 100m : rateValue.Value;
            var total = Math.Round(baseValue.Value * normalizedRate, 2, MidpointRounding.AwayFromZero);
            SetStringPropertyIfPresent(totales, totalProperty, FormatDecimal(total));
        }

        private static decimal ComputeTruncatedIvaTotal(object totales)
        {
            decimal total = 0m;
            total += ComputeIvaProduct(totales, "MontoGravadoI1", "ITBIS1");
            total += ComputeIvaProduct(totales, "MontoGravadoI2", "ITBIS2");
            total += ComputeIvaProduct(totales, "MontoGravadoI3", "ITBIS3");
            return Math.Truncate(total * 100m) / 100m;
        }

        private static decimal ComputeIvaProduct(object totales, string baseProperty, string rateProperty)
        {
            var baseValue = GetDecimalProperty(totales, baseProperty);
            var rateValue = GetDecimalProperty(totales, rateProperty);
            if (!baseValue.HasValue || !rateValue.HasValue)
            {
                return 0m;
            }

            var normalizedRate = rateValue.Value > 1m ? rateValue.Value / 100m : rateValue.Value;
            return baseValue.Value * normalizedRate;
        }

        private static decimal? GetDecimalProperty(object target, string propertyName)
        {
            var property = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            var rawValue = property?.GetValue(target)?.ToString();
            if (string.IsNullOrWhiteSpace(rawValue))
            {
                return null;
            }

            if (decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.InvariantCulture, out var value) ||
                decimal.TryParse(rawValue, NumberStyles.Any, CultureInfo.CurrentCulture, out value))
            {
                return value;
            }

            return null;
        }

        private static decimal SumDecimalProperties(object target, params string[] propertyNames)
        {
            decimal sum = 0m;
            foreach (var propertyName in propertyNames)
            {
                var value = GetDecimalProperty(target, propertyName);
                if (value.HasValue)
                {
                    sum += value.Value;
                }
            }

            return Math.Round(sum, 2, MidpointRounding.AwayFromZero);
        }

        private static bool HasAnyDecimalValue(object target, params string[] propertyNames)
        {
            foreach (var propertyName in propertyNames)
            {
                if (GetDecimalProperty(target, propertyName).HasValue)
                {
                    return true;
                }
            }

            return false;
        }

        private static void SetStringPropertyIfPresent(object target, string propertyName, string? value)
        {
            if (target == null || string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            var property = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (property == null || !property.CanWrite || property.PropertyType != typeof(string))
            {
                return;
            }

            property.SetValue(target, value);
        }

        private static void SetStringPropertyIfMissing(object target, string propertyName, string? value)
        {
            if (target == null || string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            var property = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (property == null || !property.CanWrite || property.PropertyType != typeof(string))
            {
                return;
            }

            var currentValue = property.GetValue(target)?.ToString();
            if (!string.IsNullOrWhiteSpace(currentValue))
            {
                return;
            }

            property.SetValue(target, value);
        }

        private static string FormatDecimal(decimal value) => value.ToString("0.00", CultureInfo.InvariantCulture);

        private static void PopulateInformacionReferencia(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap)
        {
            SetNestedValueIfPresent(ecf, "InformacionReferencia.NCFModificado", GetVal(row, colMap, "NCFModificado"));
            SetNestedValueIfPresent(ecf, "InformacionReferencia.RNCOtroContribuyente", GetVal(row, colMap, "RNCOtroContribuyente"));
            SetNestedValueIfPresent(ecf, "InformacionReferencia.FechaNCFModificado", GetVal(row, colMap, "FechaNCFModificado"));
            SetNestedValueIfPresent(ecf, "InformacionReferencia.CodigoModificacion", GetVal(row, colMap, "CodigoModificacion"));
            SetNestedValueIfPresent(ecf, "InformacionReferencia.RazonModificacion", GetVal(row, colMap, "RazonModificacion"));
        }

        private static void PopulateHeaderAdditionalTaxes(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap)
        {
            if (ecf is not Ecf45 ecf45)
            {
                return;
            }

            var impuestos = new ImpuestosAdicionales45();

            for (int i = 1; i <= 20; i++)
            {
                string suffix = $"[{i}]";
                var tipo = GetVal(row, colMap, "TipoImpuesto" + suffix);
                var tasa = GetVal(row, colMap, "TasaImpuestoAdicional" + suffix);
                var especifico = GetVal(row, colMap, "MontoImpuestoSelectivoConsumoEspecifico" + suffix);
                var advalorem = GetVal(row, colMap, "MontoImpuestoSelectivoConsumoAdvalorem" + suffix);
                var otros = GetVal(row, colMap, "OtrosImpuestosAdicionales" + suffix);

                if (string.IsNullOrWhiteSpace(tipo) &&
                    string.IsNullOrWhiteSpace(tasa) &&
                    string.IsNullOrWhiteSpace(especifico) &&
                    string.IsNullOrWhiteSpace(advalorem) &&
                    string.IsNullOrWhiteSpace(otros))
                {
                    continue;
                }

                impuestos.ImpuestoAdicional.Add(new ImpuestoAdicionalEncabezado45
                {
                    TipoImpuesto = tipo ?? string.Empty,
                    TasaImpuestoAdicional = tasa ?? string.Empty,
                    MontoImpuestoSelectivoConsumoEspecifico = especifico ?? string.Empty,
                    MontoImpuestoSelectivoConsumoAdvalorem = advalorem ?? string.Empty,
                    OtrosImpuestosAdicionales = otros ?? string.Empty
                });
            }

            if (impuestos.ImpuestoAdicional.Count > 0)
            {
                ecf45.Encabezado.Totales.ImpuestosAdicionales = impuestos;
            }
        }

        private static void PopulatePaymentTable(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap)
        {
            var idDocProperty = ecf.GetType().GetProperty("Encabezado", BindingFlags.Public | BindingFlags.Instance)?.PropertyType
                .GetProperty("IdDoc", BindingFlags.Public | BindingFlags.Instance);
            var encabezado = ecf.GetType().GetProperty("Encabezado", BindingFlags.Public | BindingFlags.Instance)?.GetValue(ecf);
            var idDoc = idDocProperty?.GetValue(encabezado);
            if (idDoc == null)
            {
                return;
            }

            var tableProperty = idDoc.GetType().GetProperty("TablaFormasPago", BindingFlags.Public | BindingFlags.Instance);
            if (tableProperty == null || !tableProperty.CanWrite)
            {
                return;
            }

            var table = tableProperty.GetValue(idDoc) ?? Activator.CreateInstance(tableProperty.PropertyType);
            if (table == null)
            {
                return;
            }

            var listProperty = tableProperty.PropertyType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType));
            if (listProperty?.GetValue(table) is not System.Collections.IList list)
            {
                return;
            }

            var elementType = listProperty.PropertyType.GetGenericArguments().FirstOrDefault();
            if (elementType == null)
            {
                return;
            }

            for (int i = 1; i <= 7; i++)
            {
                var forma = GetVal(row, colMap, $"FormaPago[{i}]");
                var monto = GetVal(row, colMap, $"MontoPago[{i}]");
                if (string.IsNullOrWhiteSpace(forma) && string.IsNullOrWhiteSpace(monto))
                {
                    continue;
                }

                var item = Activator.CreateInstance(elementType);
                if (item == null)
                {
                    continue;
                }

                SetPropertyIfPresent(item, "FormaPago", forma);
                SetPropertyIfPresent(item, "MontoPago", monto);
                list.Add(item);
            }

            if (list.Count > 0)
            {
                tableProperty.SetValue(idDoc, table);
            }
        }

        private static void PopulatePhoneTable(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap)
        {
            var encabezado = ecf.GetType().GetProperty("Encabezado", BindingFlags.Public | BindingFlags.Instance)?.GetValue(ecf);
            var emisor = encabezado?.GetType().GetProperty("Emisor", BindingFlags.Public | BindingFlags.Instance)?.GetValue(encabezado);
            if (emisor == null)
            {
                return;
            }

            var tableProperty = emisor.GetType().GetProperty("TablaTelefonoEmisor", BindingFlags.Public | BindingFlags.Instance);
            if (tableProperty == null || !tableProperty.CanWrite)
            {
                return;
            }

            var table = tableProperty.GetValue(emisor) ?? Activator.CreateInstance(tableProperty.PropertyType);
            if (table == null)
            {
                return;
            }

            var listProperty = tableProperty.PropertyType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType));
            if (listProperty?.GetValue(table) is not System.Collections.IList list)
            {
                return;
            }

            for (int i = 1; i <= 3; i++)
            {
                var phone = GetVal(row, colMap, $"TelefonoEmisor[{i}]");
                if (!string.IsNullOrWhiteSpace(phone))
                {
                    list.Add(phone);
                }
            }

            if (list.Count > 0)
            {
                tableProperty.SetValue(emisor, table);
            }
        }

        private static void PopulateAdditionalInfo(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap)
        {
            var encabezado = ecf.GetType().GetProperty("Encabezado", BindingFlags.Public | BindingFlags.Instance)?.GetValue(ecf);
            if (encabezado == null)
            {
                return;
            }

            var infoProperty = encabezado.GetType().GetProperty("InformacionesAdicionales", BindingFlags.Public | BindingFlags.Instance);
            if (infoProperty == null || !infoProperty.CanWrite)
            {
                return;
            }

            var info = infoProperty.GetValue(encabezado) ?? Activator.CreateInstance(infoProperty.PropertyType);
            if (info == null)
            {
                return;
            }

            SetPropertyIfPresent(info, "FechaEmbarque", GetVal(row, colMap, "FechaEmbarque"));
            SetPropertyIfPresent(info, "NumeroEmbarque", GetVal(row, colMap, "NumeroEmbarque"));
            SetPropertyIfPresent(info, "NumeroContenedor", GetVal(row, colMap, "NumeroContenedor"));
            SetPropertyIfPresent(info, "NumeroReferencia", GetVal(row, colMap, "NumeroReferencia"));
            SetPropertyIfPresent(info, "PesoBruto", GetVal(row, colMap, "PesoBruto"));
            SetPropertyIfPresent(info, "PesoNeto", GetVal(row, colMap, "PesoNeto"));
            SetPropertyIfPresent(info, "UnidadPesoBruto", GetVal(row, colMap, "UnidadPesoBruto"));
            SetPropertyIfPresent(info, "UnidadPesoNeto", GetVal(row, colMap, "UnidadPesoNeto"));
            SetPropertyIfPresent(info, "CantidadBulto", GetVal(row, colMap, "CantidadBulto"));
            SetPropertyIfPresent(info, "UnidadBulto", GetVal(row, colMap, "UnidadBulto"));
            SetPropertyIfPresent(info, "VolumenBulto", GetVal(row, colMap, "VolumenBulto"));
            SetPropertyIfPresent(info, "UnidadVolumen", GetVal(row, colMap, "UnidadVolumen"));

            if (HasAnyStringPropertyValue(info))
            {
                infoProperty.SetValue(encabezado, info);
            }
        }

        private static void PopulateTransport(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap)
        {
            var encabezado = ecf.GetType().GetProperty("Encabezado", BindingFlags.Public | BindingFlags.Instance)?.GetValue(ecf);
            if (encabezado == null)
            {
                return;
            }

            var transportProperty = encabezado.GetType().GetProperty("Transporte", BindingFlags.Public | BindingFlags.Instance);
            if (transportProperty == null || !transportProperty.CanWrite)
            {
                return;
            }

            var transport = transportProperty.GetValue(encabezado) ?? Activator.CreateInstance(transportProperty.PropertyType);
            if (transport == null)
            {
                return;
            }

            SetPropertyIfPresent(transport, "Conductor", GetVal(row, colMap, "Conductor"));
            SetPropertyIfPresent(transport, "DocumentoTransporte", GetVal(row, colMap, "DocumentoTransporte"));
            SetPropertyIfPresent(transport, "Ficha", GetVal(row, colMap, "Ficha"));
            SetPropertyIfPresent(transport, "Placa", GetVal(row, colMap, "Placa"));
            SetPropertyIfPresent(transport, "RutaTransporte", GetVal(row, colMap, "RutaTransporte"));
            SetPropertyIfPresent(transport, "ZonaTransporte", GetVal(row, colMap, "ZonaTransporte"));
            SetPropertyIfPresent(transport, "NumeroAlbaran", GetVal(row, colMap, "NumeroAlbaran"));
            SetPropertyIfPresent(transport, "ViaTransporte", GetVal(row, colMap, "ViaTransporte"));

            if (HasAnyStringPropertyValue(transport))
            {
                transportProperty.SetValue(encabezado, transport);
            }
        }

        private static void PopulateItems(EcfBase ecf, IXLRow row, Dictionary<string, int> colMap, string tipoEcf)
        {
            var detallesProperty = ecf.GetType().GetProperty("DetallesItems");
            if (detallesProperty?.GetValue(ecf) is not System.Collections.IList detallesItems)
            {
                return;
            }

            var itemType = detallesProperty.PropertyType.GetGenericArguments().FirstOrDefault();
            if (itemType == null)
            {
                return;
            }

            for (int i = 1; i <= 100; i++)
            {
                string suffix = $"[{i}]";
                string itemName = GetVal(row, colMap, "NombreItem" + suffix);
                if (i == 1 && string.IsNullOrEmpty(itemName))
                {
                    itemName = GetVal(row, colMap, "NombreItem");
                }

                if (string.IsNullOrEmpty(itemName))
                {
                    continue;
                }

                var item = Activator.CreateInstance(itemType);
                if (item == null)
                {
                    continue;
                }

                SetPropertyIfPresent(item, "NumeroLinea", i);
                SetPropertyIfPresent(item, "NombreItem", itemName);
                SetPropertyIfPresent(item, "IndicadorFacturacion", GetVal(row, colMap, "IndicadorFacturacion" + suffix) ?? GetVal(row, colMap, "IndicadorFacturacion"));
                PopulateRetencion(item, row, colMap, i, tipoEcf);
                SetPropertyIfPresent(item, "IndicadorBienoServicio", GetVal(row, colMap, "IndicadorBienoServicio" + suffix) ?? GetVal(row, colMap, "IndicadorBienoServicio"));
                SetPropertyIfPresent(item, "DescripcionItem", GetVal(row, colMap, "DescripcionItem" + suffix) ?? GetVal(row, colMap, "DescripcionItem"));
                SetPropertyIfPresent(item, "CantidadItem", GetVal(row, colMap, "CantidadItem" + suffix) ?? GetVal(row, colMap, "CantidadItem"));
                SetPropertyIfPresent(item, "UnidadMedida", GetVal(row, colMap, "UnidadMedida" + suffix) ?? GetVal(row, colMap, "UnidadMedida"));
                SetPropertyIfPresent(item, "CantidadReferencia", GetVal(row, colMap, "CantidadReferencia" + suffix) ?? GetVal(row, colMap, "CantidadReferencia"));
                SetPropertyIfPresent(item, "UnidadReferencia", GetVal(row, colMap, "UnidadReferencia" + suffix) ?? GetVal(row, colMap, "UnidadReferencia"));
                SetPropertyIfPresent(item, "GradosAlcohol", GetVal(row, colMap, "GradosAlcohol" + suffix) ?? GetVal(row, colMap, "GradosAlcohol"));
                SetPropertyIfPresent(item, "PrecioUnitarioReferencia", GetVal(row, colMap, "PrecioUnitarioReferencia" + suffix) ?? GetVal(row, colMap, "PrecioUnitarioReferencia"));
                SetPropertyIfPresent(item, "FechaElaboracion", GetVal(row, colMap, "FechaElaboracion" + suffix) ?? GetVal(row, colMap, "FechaElaboracion"));
                SetPropertyIfPresent(item, "FechaVencimientoItem", GetVal(row, colMap, "FechaVencimientoItem" + suffix) ?? GetVal(row, colMap, "FechaVencimientoItem"));
                SetPropertyIfPresent(item, "PrecioUnitarioItem", GetVal(row, colMap, "PrecioUnitarioItem" + suffix) ?? GetVal(row, colMap, "PrecioUnitarioItem"));
                SetPropertyIfPresent(item, "DescuentoMonto", GetVal(row, colMap, "DescuentoMonto" + suffix) ?? GetVal(row, colMap, "DescuentoMonto"));
                PopulateSubDescuentoTable(item, row, colMap, i);
                SetPropertyIfPresent(item, "RecargoMonto", GetVal(row, colMap, "RecargoMonto" + suffix) ?? GetVal(row, colMap, "RecargoMonto"));
                PopulateSubRecargoTable(item, row, colMap, i);
                PopulateSubcantidadTable(item, row, colMap, i);
                PopulateAdditionalTaxTable(item, row, colMap, i);
                PopulateOtherCurrencyDetail(item, row, colMap, i);
                SetPropertyIfPresent(item, "MontoItem", GetVal(row, colMap, "MontoItem" + suffix) ?? GetVal(row, colMap, "MontoItem"));

                detallesItems.Add(item);
            }

            if (ecf is Ecf41 && detallesItems.Count == 1)
            {
                EnsureE41RetencionFromTotals(detallesItems[0], row, colMap);
            }
        }

        private static void PopulateRetencion(object item, IXLRow row, Dictionary<string, int> colMap, int itemIndex, string tipoEcf)
        {
            var retencionProperty = item.GetType().GetProperty("Retencion", BindingFlags.Public | BindingFlags.Instance);
            if (retencionProperty == null || !retencionProperty.CanWrite)
            {
                return;
            }

            string suffix = $"[{itemIndex}]";
            string? indicador = GetVal(row, colMap, "IndicadorAgenteRetencionoPercepcion" + suffix) ?? GetVal(row, colMap, "IndicadorAgenteRetencionoPercepcion");
            string? itbisRetenido = GetVal(row, colMap, "MontoITBISRetenido" + suffix) ?? GetVal(row, colMap, "MontoITBISRetenido");
            string? isrRetenido = GetVal(row, colMap, "MontoISRRetenido" + suffix) ?? GetVal(row, colMap, "MontoISRRetenido");

            if (string.IsNullOrWhiteSpace(indicador) &&
                string.IsNullOrWhiteSpace(itbisRetenido) &&
                string.IsNullOrWhiteSpace(isrRetenido) &&
                !string.Equals(tipoEcf, "41", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            var retencion = retencionProperty.GetValue(item) ?? Activator.CreateInstance(retencionProperty.PropertyType);
            if (retencion == null)
            {
                return;
            }

            if (string.Equals(tipoEcf, "41", StringComparison.OrdinalIgnoreCase) && string.IsNullOrWhiteSpace(indicador))
            {
                indicador = "1";
            }

            SetPropertyIfPresent(retencion, "IndicadorAgenteRetencionoPercepcion", indicador);
            SetPropertyIfPresent(retencion, "MontoITBISRetenido", itbisRetenido);
            SetPropertyIfPresent(retencion, "MontoISRRetenido", isrRetenido);
            retencionProperty.SetValue(item, retencion);
        }

        private static void EnsureE41RetencionFromTotals(object item, IXLRow row, Dictionary<string, int> colMap)
        {
            var retencionProperty = item.GetType().GetProperty("Retencion", BindingFlags.Public | BindingFlags.Instance);
            if (retencionProperty?.GetValue(item) is not object retencion)
            {
                return;
            }

            string? totalItbisRetenido = GetVal(row, colMap, "TotalITBISRetenido");
            string? totalIsrRetencion = GetVal(row, colMap, "TotalISRRetencion");

            if (!string.IsNullOrWhiteSpace(totalItbisRetenido))
            {
                SetPropertyIfPresent(retencion, "MontoITBISRetenido", totalItbisRetenido);
            }

            if (!string.IsNullOrWhiteSpace(totalIsrRetencion))
            {
                SetPropertyIfPresent(retencion, "MontoISRRetenido", totalIsrRetencion);
            }

            SetPropertyIfPresent(retencion, "IndicadorAgenteRetencionoPercepcion", "1");
            retencionProperty.SetValue(item, retencion);
        }

        private static void PopulateSubDescuentoTable(object item, IXLRow row, Dictionary<string, int> colMap, int itemIndex)
        {
            var tableProperty = item.GetType().GetProperty("TablaSubDescuento", BindingFlags.Public | BindingFlags.Instance);
            if (tableProperty == null || !tableProperty.CanWrite)
            {
                return;
            }

            var tableType = tableProperty.PropertyType;
            var table = tableProperty.GetValue(item) ?? Activator.CreateInstance(tableType);
            if (table == null)
            {
                return;
            }

            var listProperty = tableType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType));

            if (listProperty == null)
            {
                return;
            }

            if (listProperty.GetValue(table) is not System.Collections.IList list)
            {
                return;
            }

            var elementType = listProperty.PropertyType.GetGenericArguments().FirstOrDefault();
            if (elementType == null)
            {
                return;
            }

            string suffix = $"[{itemIndex}]";
            for (int i = 1; i <= 5; i++)
            {
                string subSuffix = $"{suffix}[{i}]";
                string tipo = GetVal(row, colMap, "TipoSubDescuento" + subSuffix);
                string porcentaje = GetVal(row, colMap, "SubDescuentoPorcentaje" + subSuffix);
                string monto = GetVal(row, colMap, "MontoSubDescuento" + subSuffix);

                if (string.IsNullOrWhiteSpace(tipo) && string.IsNullOrWhiteSpace(porcentaje) && string.IsNullOrWhiteSpace(monto))
                {
                    continue;
                }

                var subItem = Activator.CreateInstance(elementType);
                if (subItem == null)
                {
                    continue;
                }

                SetPropertyIfPresent(subItem, "TipoSubDescuento", tipo);
                SetPropertyIfPresent(subItem, "SubDescuentoPorcentaje", porcentaje);
                SetPropertyIfPresent(subItem, "MontoSubDescuento", monto);
                list.Add(subItem);
            }

            if (list.Count > 0)
            {
                tableProperty.SetValue(item, table);
            }
        }

        private static void PopulateSubcantidadTable(object item, IXLRow row, Dictionary<string, int> colMap, int itemIndex)
        {
            var tableProperty = item.GetType().GetProperty("TablaSubcantidad", BindingFlags.Public | BindingFlags.Instance);
            if (tableProperty == null || !tableProperty.CanWrite)
            {
                return;
            }

            var table = tableProperty.GetValue(item) ?? Activator.CreateInstance(tableProperty.PropertyType);
            if (table == null)
            {
                return;
            }

            var listProperty = tableProperty.PropertyType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType));
            if (listProperty?.GetValue(table) is not System.Collections.IList list)
            {
                return;
            }

            var elementType = listProperty.PropertyType.GetGenericArguments().FirstOrDefault();
            if (elementType == null)
            {
                return;
            }

            string suffix = $"[{itemIndex}]";
            for (int i = 1; i <= 5; i++)
            {
                string subSuffix = $"{suffix}[{i}]";
                string subcantidad = GetVal(row, colMap, "Subcantidad" + subSuffix);
                string codigo = GetVal(row, colMap, "CodigoSubcantidad" + subSuffix);

                if (string.IsNullOrWhiteSpace(subcantidad) && string.IsNullOrWhiteSpace(codigo))
                {
                    continue;
                }

                var subItem = Activator.CreateInstance(elementType);
                if (subItem == null)
                {
                    continue;
                }

                SetPropertyIfPresent(subItem, "Subcantidad", subcantidad);
                SetPropertyIfPresent(subItem, "CodigoSubcantidad", codigo);
                list.Add(subItem);
            }

            if (list.Count > 0)
            {
                tableProperty.SetValue(item, table);
            }
        }

        private static void PopulateAdditionalTaxTable(object item, IXLRow row, Dictionary<string, int> colMap, int itemIndex)
        {
            var tableProperty = item.GetType().GetProperty("TablaImpuestoAdicional", BindingFlags.Public | BindingFlags.Instance);
            if (tableProperty == null || !tableProperty.CanWrite)
            {
                return;
            }

            var table = tableProperty.GetValue(item) ?? Activator.CreateInstance(tableProperty.PropertyType);
            if (table == null)
            {
                return;
            }

            var listProperty = tableProperty.PropertyType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType));
            if (listProperty?.GetValue(table) is not System.Collections.IList list)
            {
                return;
            }

            var elementType = listProperty.PropertyType.GetGenericArguments().FirstOrDefault();
            if (elementType == null)
            {
                return;
            }

            string suffix = $"[{itemIndex}]";
            for (int i = 1; i <= 5; i++)
            {
                string typeCode = GetVal(row, colMap, "TipoImpuesto" + suffix + $"[{i}]");
                if (string.IsNullOrWhiteSpace(typeCode))
                {
                    continue;
                }

                var taxItem = Activator.CreateInstance(elementType);
                if (taxItem == null)
                {
                    continue;
                }

                SetPropertyIfPresent(taxItem, "TipoImpuesto", typeCode);
                list.Add(taxItem);
            }

            if (list.Count > 0)
            {
                tableProperty.SetValue(item, table);
            }
        }

        private static void PopulateOtherCurrencyDetail(object item, IXLRow row, Dictionary<string, int> colMap, int itemIndex)
        {
            var detailProperty = item.GetType().GetProperty("OtraMonedaDetalle", BindingFlags.Public | BindingFlags.Instance);
            if (detailProperty == null || !detailProperty.CanWrite)
            {
                return;
            }

            var detail = detailProperty.GetValue(item) ?? Activator.CreateInstance(detailProperty.PropertyType);
            if (detail == null)
            {
                return;
            }

            string suffix = $"[{itemIndex}]";
            SetPropertyIfPresent(detail, "PrecioOtraMoneda", GetVal(row, colMap, "PrecioOtraMoneda" + suffix));
            SetPropertyIfPresent(detail, "DescuentoOtraMoneda", GetVal(row, colMap, "DescuentoOtraMoneda" + suffix));
            SetPropertyIfPresent(detail, "RecargoOtraMoneda", GetVal(row, colMap, "RecargoOtraMoneda" + suffix));
            SetPropertyIfPresent(detail, "MontoItemOtraMoneda", GetVal(row, colMap, "MontoItemOtraMoneda" + suffix));

            if (HasAnyStringPropertyValue(detail))
            {
                detailProperty.SetValue(item, detail);
            }
        }

        private static void PopulateSubRecargoTable(object item, IXLRow row, Dictionary<string, int> colMap, int itemIndex)
        {
            var tableProperty = item.GetType().GetProperty("TablaSubRecargo", BindingFlags.Public | BindingFlags.Instance);
            if (tableProperty == null || !tableProperty.CanWrite)
            {
                return;
            }

            var tableType = tableProperty.PropertyType;
            var table = tableProperty.GetValue(item) ?? Activator.CreateInstance(tableType);
            if (table == null)
            {
                return;
            }

            var listProperty = tableType.GetProperties(BindingFlags.Public | BindingFlags.Instance)
                .FirstOrDefault(p => typeof(System.Collections.IList).IsAssignableFrom(p.PropertyType));

            if (listProperty == null)
            {
                return;
            }

            if (listProperty.GetValue(table) is not System.Collections.IList list)
            {
                return;
            }

            var elementType = listProperty.PropertyType.GetGenericArguments().FirstOrDefault();
            if (elementType == null)
            {
                return;
            }

            string suffix = $"[{itemIndex}]";
            for (int i = 1; i <= 5; i++)
            {
                string subSuffix = $"{suffix}[{i}]";
                string tipo = GetVal(row, colMap, "TipoSubRecargo" + subSuffix);
                string porcentaje = GetVal(row, colMap, "SubRecargoPorcentaje" + subSuffix);
                string monto = GetVal(row, colMap, "MontosubRecargo" + subSuffix) ?? GetVal(row, colMap, "MontoSubRecargo" + subSuffix);

                if (string.IsNullOrWhiteSpace(tipo) && string.IsNullOrWhiteSpace(porcentaje) && string.IsNullOrWhiteSpace(monto))
                {
                    continue;
                }

                var subItem = Activator.CreateInstance(elementType);
                if (subItem == null)
                {
                    continue;
                }

                SetPropertyIfPresent(subItem, "TipoSubRecargo", tipo);
                SetPropertyIfPresent(subItem, "SubRecargoPorcentaje", porcentaje);
                SetPropertyIfPresent(subItem, "MontoSubRecargo", monto);
                list.Add(subItem);
            }

            if (list.Count > 0)
            {
                tableProperty.SetValue(item, table);
            }
        }

        private static void SetNestedValueIfPresent(object target, string path, string? value)
        {
            if (target == null || string.IsNullOrWhiteSpace(value))
            {
                return;
            }

            var current = target;
            var parts = path.Split('.');

            for (int i = 0; i < parts.Length - 1; i++)
            {
                var property = current.GetType().GetProperty(parts[i], BindingFlags.Public | BindingFlags.Instance);
                if (property == null)
                {
                    return;
                }

                var next = property.GetValue(current);
                if (next == null)
                {
                    next = Activator.CreateInstance(property.PropertyType);
                    if (next == null)
                    {
                        return;
                    }

                    property.SetValue(current, next);
                }

                current = next;
            }

            SetPropertyIfPresent(current, parts[^1], value);
        }

        private static void SetPropertyIfPresent(object target, string propertyName, object? value)
        {
            if (target == null || value == null)
            {
                return;
            }

            var property = target.GetType().GetProperty(propertyName, BindingFlags.Public | BindingFlags.Instance);
            if (property == null || !property.CanWrite)
            {
                return;
            }

            if (property.PropertyType == typeof(string))
            {
                var stringValue = Convert.ToString(value)?.Trim();
                if (string.IsNullOrEmpty(stringValue))
                {
                    return;
                }

                property.SetValue(target, stringValue);
                return;
            }

            if (property.PropertyType == typeof(int) || property.PropertyType == typeof(int?))
            {
                if (int.TryParse(Convert.ToString(value), out var intValue))
                {
                    property.SetValue(target, intValue);
                }
            }
        }

        private static bool HasAnyStringPropertyValue(object target)
        {
            foreach (var property in target.GetType().GetProperties(BindingFlags.Public | BindingFlags.Instance))
            {
                if (property.PropertyType == typeof(string))
                {
                    var value = property.GetValue(target)?.ToString();
                    if (!string.IsNullOrWhiteSpace(value))
                    {
                        return true;
                    }
                }
            }

            return false;
        }

        private static bool RowHasData(IXLRow row, Dictionary<string, int> colMap)
        {
            foreach (var key in new[] { "TipoeCF", "TipoEcf", "eNCF", "ENCF", "RNCEmisor", "NombreItem" })
            {
                if (!string.IsNullOrWhiteSpace(GetVal(row, colMap, key)))
                {
                    return true;
                }
            }

            return false;
        }

        private static string? GetVal(IXLRow row, Dictionary<string, int> colMap, string colName)
        {
            colName = colName?.Trim() ?? string.Empty;
            if (!colMap.ContainsKey(colName)) return null;
            var cell = row.Cell(colMap[colName]);
            if (cell.IsEmpty()) return null;

            // If it's a date, ensure it's in dd-MM-yyyy format as expected by DGII
            if (cell.DataType == XLDataType.DateTime)
            {
                return cell.GetDateTime().ToString("dd-MM-yyyy");
            }

            string val = cell.GetFormattedString().Trim();
            if (string.IsNullOrEmpty(val) || val.Equals("#e", StringComparison.OrdinalIgnoreCase)) 
                return null;
            return val;
        }
    }
}
