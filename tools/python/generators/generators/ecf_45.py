"""
Generador para ECF-45 (Gubernamental Electronico)
XSD: e-CF 45 v.1.0.xsd
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date, is_empty


class ECF45Generator(ECFGenerator):
    """Generador para ECF-45 - Gubernamental"""

    XSD_FILE = "e-CF 45 v.1.0.xsd"
    TIPO_ECF = "45"

    def _add_tabla_formas_pago(self, parent):
        tabla = ET.SubElement(parent, "TablaFormasPago")
        count = 0
        for i in range(1, 8):
            forma = self.row.get(f"FormaPago[{i}]")
            monto = self.row.get(f"MontoPago[{i}]")
            if is_empty(forma) and is_empty(monto):
                continue

            count += 1
            forma_pago = ET.SubElement(tabla, "FormaDePago")
            create_element(forma_pago, "FormaPago", forma)
            create_element(forma_pago, "MontoPago", monto)

        if count == 0:
            parent.remove(tabla)

    def _add_tabla_telefono_emisor(self, parent):
        telefonos = [
            self.row.get("TelefonoEmisor[1]"),
            self.row.get("TelefonoEmisor[2]"),
            self.row.get("TelefonoEmisor[3]"),
        ]
        values = [str(phone).strip() for phone in telefonos if not is_empty(phone)]
        if not values:
            return

        tabla = ET.SubElement(parent, "TablaTelefonoEmisor")
        for phone in values:
            create_element(tabla, "TelefonoEmisor", phone)

    def _add_informaciones_adicionales(self):
        fields = [
            ("FechaEmbarque", format_date(self.row.get("FechaEmbarque"))),
            ("NumeroEmbarque", self.row.get("NumeroEmbarque")),
            ("NumeroContenedor", self.row.get("NumeroContenedor ")),
            ("NumeroReferencia", self.row.get("NumeroReferencia")),
            ("PesoBruto", self.row.get("PesoBruto")),
            ("PesoNeto", self.row.get("PesoNeto")),
            ("UnidadPesoBruto", self.row.get("UnidadPesoBruto")),
            ("UnidadPesoNeto", self.row.get("UnidadPesoNeto")),
            ("CantidadBulto", self.row.get("CantidadBulto")),
            ("UnidadBulto", self.row.get("UnidadBulto")),
            ("VolumenBulto", self.row.get("VolumenBulto")),
            ("UnidadVolumen", self.row.get("UnidadVolumen")),
        ]
        if not any(not is_empty(value) for _, value in fields):
            return

        info = ET.SubElement(self.encabezado, "InformacionesAdicionales")
        for name, value in fields:
            create_element(info, name, value)

    def _add_transporte(self):
        fields = [
            ("Conductor", self.row.get("Conductor")),
            ("DocumentoTransporte", self.row.get("DocumentoTransporte")),
            ("Ficha", self.row.get("Ficha")),
            ("Placa", self.row.get("Placa")),
            ("RutaTransporte", self.row.get("RutaTransporte")),
            ("ZonaTransporte", self.row.get("ZonaTransporte")),
            ("NumeroAlbaran", self.row.get("NumeroAlbaran")),
        ]
        if not any(not is_empty(value) for _, value in fields):
            return

        transporte = ET.SubElement(self.encabezado, "Transporte")
        for name, value in fields:
            create_element(transporte, name, value)

    def _add_impuestos_adicionales_totales(self, parent):
        rows = []
        for i in range(1, 5):
            tipo = self.row.get(f"TipoImpuesto[{i}]")
            tasa = self.row.get(f"TasaImpuestoAdicional[{i}]")
            monto_especifico = self.row.get(f"MontoImpuestoSelectivoConsumoEspecifico[{i}]")
            monto_advalorem = self.row.get(f"MontoImpuestoSelectivoConsumoAdvalorem[{i}]")
            otros = self.row.get(f"OtrosImpuestosAdicionales[{i}]")
            if all(is_empty(v) for v in (tipo, tasa, monto_especifico, monto_advalorem, otros)):
                continue
            rows.append((tipo, tasa, monto_especifico, monto_advalorem, otros))

        if not rows:
            return

        tabla = ET.SubElement(parent, "ImpuestosAdicionales")
        for tipo, tasa, monto_especifico, monto_advalorem, otros in rows:
            impuesto = ET.SubElement(tabla, "ImpuestoAdicional")
            create_element(impuesto, "TipoImpuesto", tipo)
            create_element(impuesto, "TasaImpuestoAdicional", tasa)
            create_element(impuesto, "MontoImpuestoSelectivoConsumoEspecifico", monto_especifico)
            create_element(impuesto, "MontoImpuestoSelectivoConsumoAdvalorem", monto_advalorem)
            create_element(impuesto, "OtrosImpuestosAdicionales", otros)

    def _add_tabla_subcantidad(self, parent, suffix):
        rows = []
        for i in range(1, 6):
            subcantidad = self.row.get(f"Subcantidad{suffix}[{i}]")
            codigo = self.row.get(f"CodigoSubcantidad{suffix}[{i}]")
            if all(is_empty(v) for v in (subcantidad, codigo)):
                continue
            rows.append((subcantidad, codigo))

        if not rows:
            return

        tabla = ET.SubElement(parent, "TablaSubcantidad")
        for subcantidad, codigo in rows:
            item = ET.SubElement(tabla, "SubcantidadItem")
            create_element(item, "Subcantidad", subcantidad)
            create_element(item, "CodigoSubcantidad", codigo)

    def _add_tabla_impuesto_adicional_item(self, parent, suffix):
        tipos = []
        for i in range(1, 3):
            tipo = self.row.get(f"TipoImpuesto{suffix}[{i}]")
            if not is_empty(tipo):
                tipos.append(tipo)

        if not tipos:
            return

        tabla = ET.SubElement(parent, "TablaImpuestoAdicional")
        for tipo in tipos:
            impuesto = ET.SubElement(tabla, "ImpuestoAdicional")
            create_element(impuesto, "TipoImpuesto", tipo)

    def _add_otra_moneda_detalle(self, parent, suffix):
        precio = self.row.get(f"PrecioOtraMoneda{suffix}")
        monto = self.row.get(f"MontoItemOtraMoneda{suffix}")
        descuento = self.row.get(f"DescuentoOtraMoneda{suffix}")
        recargo = self.row.get(f"RecargoOtraMoneda{suffix}")
        if all(is_empty(v) for v in (precio, monto, descuento, recargo)):
            return

        otra_moneda = ET.SubElement(parent, "OtraMonedaDetalle")
        create_element(otra_moneda, "PrecioOtraMoneda", precio)
        create_element(otra_moneda, "DescuentoOtraMoneda", descuento)
        create_element(otra_moneda, "RecargoOtraMoneda", recargo)
        create_element(otra_moneda, "MontoItemOtraMoneda", monto)

    def _add_id_doc(self):
        """IdDoc para ECF-45 segun XSD"""
        iddoc = ET.SubElement(self.encabezado, "IdDoc")

        create_element(iddoc, "TipoeCF", "45")
        create_element(iddoc, "eNCF", self.row.get("ENCF"))
        create_element(iddoc, "FechaVencimientoSecuencia", format_date(self.row.get("FechaVencimientoSecuencia")), default_val="31-12-2028")
        create_element(iddoc, "IndicadorEnvioDiferido", self.row.get("IndicadorEnvioDiferido"))
        create_element(iddoc, "IndicadorMontoGravado", self.row.get("IndicadorMontoGravado"), default_val="0")
        create_element(iddoc, "IndicadorServicioTodoIncluido", self.row.get("IndicadorServicioTodoIncluido"))
        create_element(iddoc, "TipoIngresos", self.row.get("TipoIngresos"), default_val="01", pad_zero=2)
        create_element(iddoc, "TipoPago", self.row.get("TipoPago"), default_val="1")
        create_element(iddoc, "FechaLimitePago", format_date(self.row.get("FechaLimitePago")))
        create_element(iddoc, "TerminoPago", self.row.get("TerminoPago"))
        self._add_tabla_formas_pago(iddoc)
        create_element(iddoc, "TipoCuentaPago", self.row.get("TipoCuentaPago"))
        create_element(iddoc, "NumeroCuentaPago", self.row.get("NumeroCuentaPago"))
        create_element(iddoc, "BancoPago", self.row.get("BancoPago"))
        create_element(iddoc, "TotalPaginas", self.row.get("TotalPaginas"))

    def _add_emisor(self):
        """Emisor para ECF-45 segun XSD"""
        emisor = ET.SubElement(self.encabezado, "Emisor")
        create_element(emisor, "RNCEmisor", self.row.get("RNCEmisor"), default_val="130252181")
        create_element(emisor, "RazonSocialEmisor", self.row.get("RazonSocialEmisor"), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "NombreComercial", self.row.get("NombreComercial"), default_val="DOCUMENTOS ELECTRONICOS DE 02")
        create_element(emisor, "Sucursal", self.row.get("Sucursal"))
        create_element(emisor, "DireccionEmisor", self.row.get("DireccionEmisor"), default_val="AVE. ISABEL AGUIAR NO. 269, ZONA INDUSTRIAL DE HERRERA")
        create_element(emisor, "Municipio", self.row.get("Municipio"), default_val="010100", pad_zero=6)
        create_element(emisor, "Provincia", self.row.get("Provincia"), default_val="010000", pad_zero=6)
        self._add_tabla_telefono_emisor(emisor)
        create_element(emisor, "CorreoEmisor", self.row.get("CorreoEmisor"), default_val="DOCUMENTOSELECTRONICOSDE0612345678969789+9000000000000000000000000000001@123.COM")
        create_element(emisor, "WebSite", self.row.get("WebSite"), default_val="www.facturaelectronica.com")
        create_element(emisor, "ActividadEconomica", self.row.get("ActividadEconomica"))
        create_element(emisor, "CodigoVendedor", self.row.get("CodigoVendedor"))
        create_element(emisor, "NumeroFacturaInterna", self.row.get("NumeroFacturaInterna"))
        create_element(emisor, "NumeroPedidoInterno", self.row.get("NumeroPedidoInterno"))
        create_element(emisor, "ZonaVenta", self.row.get("ZonaVenta"))
        create_element(emisor, "RutaVenta", self.row.get("RutaVenta"))
        create_element(emisor, "InformacionAdicionalEmisor", self.row.get("InformacionAdicionalEmisor"))
        create_element(emisor, "FechaEmision", format_date(self.row.get("FechaEmision")))

    def _add_comprador(self):
        """Comprador para ECF-45 segun XSD"""
        comprador = ET.SubElement(self.encabezado, "Comprador")
        create_element(comprador, "RNCComprador", self.row.get("RNCComprador"))
        create_element(comprador, "RazonSocialComprador", self.row.get("RazonSocialComprador"))
        create_element(comprador, "ContactoComprador", self.row.get("ContactoComprador"))
        create_element(comprador, "CorreoComprador", self.row.get("CorreoComprador") or self.row.get("Correo"))
        create_element(comprador, "DireccionComprador", self.row.get("DireccionComprador"))
        create_element(comprador, "MunicipioComprador", self.row.get("MunicipioComprador"), pad_zero=6)
        create_element(comprador, "ProvinciaComprador", self.row.get("ProvinciaComprador"), pad_zero=6)
        create_element(comprador, "FechaEntrega", format_date(self.row.get("FechaEntrega")))
        create_element(comprador, "ContactoEntrega", self.row.get("ContactoEntrega"))
        create_element(comprador, "DireccionEntrega", self.row.get("DireccionEntrega"))
        create_element(comprador, "TelefonoAdicional", self.row.get("TelefonoAdicional"))
        create_element(comprador, "FechaOrdenCompra", format_date(self.row.get("FechaOrdenCompra")))
        create_element(comprador, "NumeroOrdenCompra", self.row.get("NumeroOrdenCompra"))
        create_element(comprador, "CodigoInternoComprador", self.row.get("CodigoInternoComprador"))
        create_element(comprador, "ResponsablePago", self.row.get("ResponsablePago"))
        create_element(comprador, "InformacionAdicionalComprador", self.row.get("InformacionAdicionalComprador"))
        create_element(comprador, "CodigoGubernamental", self.row.get("CodigoGubernamental"))
        create_element(comprador, "Dependencia", self.row.get("Dependencia"))

    def _add_totales(self):
        """Totales para ECF-45"""
        totales = ET.SubElement(self.encabezado, "Totales")
        create_element(totales, "MontoGravadoTotal", self.row.get("MontoGravadoTotal"))
        create_element(totales, "MontoGravadoI1", self.row.get("MontoGravadoI1"))
        create_element(totales, "MontoGravadoI2", self.row.get("MontoGravadoI2"))
        create_element(totales, "MontoGravadoI3", self.row.get("MontoGravadoI3"))
        create_element(totales, "MontoExento", self.row.get("MontoExento"))
        create_element(totales, "ITBIS1", self.row.get("ITBIS1"))
        create_element(totales, "ITBIS2", self.row.get("ITBIS2"))
        create_element(totales, "ITBIS3", self.row.get("ITBIS3"))
        create_element(totales, "TotalITBIS", self.row.get("TotalITBIS"))
        create_element(totales, "TotalITBIS1", self.row.get("TotalITBIS1"))
        create_element(totales, "TotalITBIS2", self.row.get("TotalITBIS2"))
        create_element(totales, "TotalITBIS3", self.row.get("TotalITBIS3"))
        create_element(totales, "MontoImpuestoAdicional", self.row.get("MontoImpuestoAdicional"))
        self._add_impuestos_adicionales_totales(totales)
        create_element(totales, "MontoTotal", self.row.get("MontoTotal"), default_val="0")
        create_element(totales, "MontoNoFacturable", self.row.get("MontoNoFacturable"))
        create_element(totales, "MontoPeriodo", self.row.get("MontoPeriodo"))
        create_element(totales, "SaldoAnterior", self.row.get("SaldoAnterior"))
        create_element(totales, "MontoAvancePago", self.row.get("MontoAvancePago"))
        create_element(totales, "ValorPagar", self.row.get("ValorPagar"))

    def _add_detalles_items(self):
        """Items para ECF-45 con el orden del XSD"""
        detalles = ET.SubElement(self.ecf, "DetallesItems")
        items_found = 0

        for i in range(1, 101):
            suffix = f"[{i}]"
            nombre = self.row.get(f"NombreItem{suffix}")
            if i == 1 and is_empty(nombre):
                nombre = self.row.get("NombreItem")

            if is_empty(nombre):
                continue

            items_found += 1
            item = ET.SubElement(detalles, "Item")
            create_element(item, "NumeroLinea", str(items_found))
            create_element(item, "IndicadorFacturacion", self.row.get(f"IndicadorFacturacion{suffix}") or self.row.get("IndicadorFacturacion"), default_val="1")
            create_element(item, "NombreItem", nombre)
            create_element(item, "IndicadorBienoServicio", self.row.get(f"IndicadorBienoServicio{suffix}") or self.row.get("IndicadorBienoServicio"), default_val="1")
            create_element(item, "DescripcionItem", self.row.get(f"DescripcionItem{suffix}") or self.row.get("DescripcionItem"))
            create_element(item, "CantidadItem", self.row.get(f"CantidadItem{suffix}") or self.row.get("CantidadItem"), default_val="1")
            create_element(item, "UnidadMedida", self.row.get(f"UnidadMedida{suffix}") or self.row.get("UnidadMedida"))
            create_element(item, "CantidadReferencia", self.row.get(f"CantidadReferencia{suffix}") or self.row.get("CantidadReferencia"))
            create_element(item, "UnidadReferencia", self.row.get(f"UnidadReferencia{suffix}") or self.row.get("UnidadReferencia"))
            self._add_tabla_subcantidad(item, suffix)
            create_element(item, "GradosAlcohol", self.row.get(f"GradosAlcohol{suffix}") or self.row.get("GradosAlcohol"))
            create_element(item, "PrecioUnitarioReferencia", self.row.get(f"PrecioUnitarioReferencia{suffix}") or self.row.get("PrecioUnitarioReferencia"))
            create_element(item, "FechaElaboracion", format_date(self.row.get(f"FechaElaboracion{suffix}") or self.row.get("FechaElaboracion")))
            create_element(item, "FechaVencimientoItem", format_date(self.row.get(f"FechaVencimientoItem{suffix}") or self.row.get("FechaVencimientoItem")))
            create_element(item, "PrecioUnitarioItem", self.row.get(f"PrecioUnitarioItem{suffix}") or self.row.get("PrecioUnitarioItem"), default_val="0")
            create_element(item, "DescuentoMonto", self.row.get(f"DescuentoMonto{suffix}") or self.row.get("DescuentoMonto"))
            create_element(item, "RecargoMonto", self.row.get(f"RecargoMonto{suffix}") or self.row.get("RecargoMonto"))
            self._add_tabla_impuesto_adicional_item(item, suffix)
            self._add_otra_moneda_detalle(item, suffix)
            create_element(item, "MontoItem", self.row.get(f"MontoItem{suffix}") or self.row.get("MontoItem"), default_val="0")

    def _add_encabezado(self):
        self.encabezado = ET.SubElement(self.ecf, "Encabezado")
        ET.SubElement(self.encabezado, "Version").text = "1.0"
        self._add_id_doc()
        self._add_emisor()
        self._add_comprador()
        self._add_informaciones_adicionales()
        self._add_transporte()
        self._add_totales()
