"""
Generador para ECF-31 (Factura de Crédito Fiscal Electrónica)
XSD: e-CF 31 v.1.0.xsd
"""

import xml.etree.ElementTree as ET
from .ecf_base import ECFGenerator, create_element, format_date, is_empty


class ECF31Generator(ECFGenerator):
    """Generador para ECF-31 - Factura de Crédito Fiscal"""

    XSD_FILE = "e-CF 31 v.1.0.xsd"
    TIPO_ECF = "31"

    def _add_id_doc(self):
        """IdDoc para ECF-31 según XSD"""
        iddoc = ET.SubElement(self.encabezado, "IdDoc")

        # Orden EXACTO según XSD e-CF 31 v.1.0.xsd
        create_element(iddoc, "TipoeCF", "31")
        create_element(iddoc, "eNCF", self.row.get('ENCF'))
        create_element(iddoc, "FechaVencimientoSecuencia", format_date(self.row.get('FechaVencimientoSecuencia')), default_val="31-12-2026")
        create_element(iddoc, "IndicadorEnvioDiferido", self.row.get('IndicadorEnvioDiferido'))
        create_element(iddoc, "IndicadorMontoGravado", self.row.get('IndicadorMontoGravado'))
        create_element(iddoc, "IndicadorServicioTodoIncluido", self.row.get('IndicadorServicioTodoIncluido'))
        create_element(iddoc, "TipoIngresos", self.row.get('TipoIngresos'), default_val="01", pad_zero=2)
        create_element(iddoc, "TipoPago", self.row.get('TipoPago'), default_val="1")
        create_element(iddoc, "FechaLimitePago", format_date(self.row.get('FechaLimitePago')))
        create_element(iddoc, "TerminoPago", self.row.get('TerminoPago'))
        # TablaFormasPago - opcional, se omite si no hay datos
        create_element(iddoc, "TipoCuentaPago", self.row.get('TipoCuentaPago'))
        create_element(iddoc, "NumeroCuentaPago", self.row.get('NumeroCuentaPago'))
        create_element(iddoc, "BancoPago", self.row.get('BancoPago'))
        create_element(iddoc, "FechaDesde", format_date(self.row.get('FechaDesde')))
        create_element(iddoc, "FechaHasta", format_date(self.row.get('FechaHasta')))
        create_element(iddoc, "TotalPaginas", self.row.get('TotalPaginas'))

    def _add_detalles_items(self):
        """Agrega detalles de items con orden específico para ECF-31"""
        detalles = ET.SubElement(self.ecf, "DetallesItems")
        items_found = 0

        for i in range(1, 63):
            nome_col = f"NombreItem[{i}]"
            if nome_col in self.row and not is_empty(self.row[nome_col]):
                items_found += 1
                item = ET.SubElement(detalles, "Item")

                # Orden EXACTO según XSD e-CF 31 v.1.0.xsd:
                # NumeroLinea, TablaCodigosItem (opc), IndicadorFacturacion, Retencion (opc),
                # NombreItem, IndicadorBienoServicio, DescripcionItem (opc), CantidadItem,
                # UnidadMedida, CantidadReferencia (opc), UnidadReferencia (opc),
                # TablaSubcantidad (opc), GradosAlcohol (opc), PrecioUnitarioReferencia (opc),
                # FechaElaboracion, FechaVencimientoItem, PrecioUnitarioItem, ...
                create_element(item, "NumeroLinea", str(items_found))
                create_element(item, "IndicadorFacturacion",
                              self.row.get(f"IndicadorFacturacion[{i}]"), default_val="1")
                create_element(item, "NombreItem", self.row[nome_col])
                create_element(item, "IndicadorBienoServicio",
                              self.row.get(f"IndicadorBienoServicio[{i}]"), default_val="1")
                create_element(item, "CantidadItem", self.row.get(f"CantidadItem[{i}]"), default_val="1")
                create_element(item, "UnidadMedida", self.row.get(f"UnidadMedida[{i}]"))
                # Fechas VAN ANTES de PrecioUnitarioItem según XSD
                create_element(item, "FechaElaboracion", format_date(self.row.get(f"FechaElaboracion[{i}]")))
                create_element(item, "FechaVencimientoItem", format_date(self.row.get(f"FechaVencimientoItem[{i}]")))
                create_element(item, "PrecioUnitarioItem", self.row.get(f"PrecioUnitarioItem[{i}]"), default_val="0", decimals=2)
                create_element(item, "DescuentoMonto", self.row.get(f"DescuentoMonto[{i}]"), decimals=2)
                self._add_tabla_sub_descuento(item, i)
                create_element(item, "RecargoMonto", self.row.get(f"RecargoMonto[{i}]"), decimals=2)
                self._add_tabla_sub_recargo(item, i)
                create_element(item, "MontoItem", self.row.get(f"MontoItem[{i}]"), default_val="0", decimals=2)

    def _add_tabla_sub_descuento(self, item, item_index):
        """Agrega TablaSubDescuento cuando la linea tiene descuentos detallados."""
        subitems = []
        for sub_index in range(1, 13):
            tipo = self.row.get(f"TipoSubDescuento[{sub_index}][{item_index}]")
            porcentaje = self.row.get(f"SubDescuentoPorcentaje[{sub_index}][{item_index}]")
            monto = self.row.get(f"MontoSubDescuento[{sub_index}][{item_index}]")
            if any(not is_empty(v) for v in [tipo, porcentaje, monto]):
                subitems.append((tipo, porcentaje, monto))

        descuento_monto = self.row.get(f"DescuentoMonto[{item_index}]")
        try:
            descuento_total = float(descuento_monto) if not is_empty(descuento_monto) else None
        except Exception:
            descuento_total = None

        # Si la linea tiene DescuentoMonto pero no trae desglose en el Excel,
        # generamos un subdescuento monetario equivalente para mantener la
        # consistencia del detalle frente a DGII.
        if not subitems and descuento_total is not None and descuento_total > 0:
            subitems = [("$", None, f"{descuento_total:.2f}")]

        if not subitems:
            return

        # Si el Excel trae subdescuentos monetarios duplicados que exceden el descuento total
        # de la linea, conservamos solo los necesarios para cuadrar con DescuentoMonto.
        if descuento_total is not None and descuento_total >= 0:
            filtered = []
            acumulado = 0.0
            can_normalize = True
            for tipo, porcentaje, monto in subitems:
                try:
                    monto_num = float(monto) if not is_empty(monto) else None
                except Exception:
                    monto_num = None

                if tipo != "$" or monto_num is None:
                    can_normalize = False
                    break

                if acumulado >= descuento_total:
                    continue

                restante = round(descuento_total - acumulado, 2)
                if monto_num <= restante + 0.0001:
                    filtered.append((tipo, porcentaje, f"{monto_num:.2f}"))
                    acumulado = round(acumulado + monto_num, 2)
                else:
                    filtered.append((tipo, porcentaje, f"{restante:.2f}"))
                    acumulado = round(descuento_total, 2)

            if can_normalize and filtered:
                subitems = filtered

        tabla = ET.SubElement(item, "TablaSubDescuento")
        for tipo, porcentaje, monto in subitems:
            sub_descuento = ET.SubElement(tabla, "SubDescuento")
            create_element(sub_descuento, "TipoSubDescuento", tipo)
            create_element(sub_descuento, "SubDescuentoPorcentaje", porcentaje, decimals=2)
            create_element(sub_descuento, "MontoSubDescuento", monto, decimals=2)

    def _add_tabla_sub_recargo(self, item, item_index):
        """Agrega TablaSubRecargo cuando la linea tiene recargos detallados."""
        subitems = []
        for sub_index in range(1, 13):
            tipo = self.row.get(f"TipoSubRecargo[{sub_index}][{item_index}]")
            porcentaje = self.row.get(f"SubRecargoPorcentaje[{sub_index}][{item_index}]")
            monto = (
                self.row.get(f"MontosubRecargo[{sub_index}][{item_index}]")
                or self.row.get(f"MontoSubRecargo[{sub_index}][{item_index}]")
            )
            has_tipo = not is_empty(tipo)
            has_porcentaje = not is_empty(porcentaje)
            has_monto = not is_empty(monto)
            if has_tipo and (has_porcentaje or has_monto):
                subitems.append((tipo, porcentaje, monto))

        recargo_monto = self.row.get(f"RecargoMonto[{item_index}]")
        try:
            recargo_total = float(recargo_monto) if not is_empty(recargo_monto) else None
        except Exception:
            recargo_total = None

        # Si la linea tiene RecargoMonto pero no trae desglose valido en el Excel,
        # generamos un subrecargo monetario equivalente para mantener la consistencia.
        if not subitems and recargo_total is not None and recargo_total > 0:
            subitems = [("$", None, f"{recargo_total:.2f}")]

        if not subitems:
            return

        # Si el Excel trae subrecargos monetarios duplicados que exceden el recargo total
        # de la linea, conservamos solo los necesarios para cuadrar con RecargoMonto.
        if recargo_total is not None and recargo_total >= 0:
            filtered = []
            acumulado = 0.0
            can_normalize = True
            for tipo, porcentaje, monto in subitems:
                try:
                    monto_num = float(monto) if not is_empty(monto) else None
                except Exception:
                    monto_num = None

                if tipo != "$" or monto_num is None:
                    can_normalize = False
                    break

                if acumulado >= recargo_total:
                    continue

                restante = round(recargo_total - acumulado, 2)
                if monto_num <= restante + 0.0001:
                    filtered.append((tipo, porcentaje, f"{monto_num:.2f}"))
                    acumulado = round(acumulado + monto_num, 2)
                else:
                    filtered.append((tipo, porcentaje, f"{restante:.2f}"))
                    acumulado = round(recargo_total, 2)

            if can_normalize and filtered:
                subitems = filtered

        tabla = ET.SubElement(item, "TablaSubRecargo")
        for tipo, porcentaje, monto in subitems:
            sub_recargo = ET.SubElement(tabla, "SubRecargo")
            create_element(sub_recargo, "TipoSubRecargo", tipo)
            create_element(sub_recargo, "SubRecargoPorcentaje", porcentaje, decimals=2)
            create_element(sub_recargo, "MontoSubRecargo", monto, decimals=2)
