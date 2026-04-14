import os
import re
import sys
from openpyxl import load_workbook


ENCF_PATTERN = re.compile(r"^(E\d{2})(\d+)$")


def increment_encf_value(value, increase):
    if value is None:
        return None, False

    text = str(value).strip()
    if not text:
        return value, False

    match = ENCF_PATTERN.match(text)
    if not match:
        return value, False

    prefix, numeric_part = match.groups()
    new_value = f"{prefix}{str(int(numeric_part) + increase).zfill(len(numeric_part))}"
    return new_value, new_value != text


def update_excel_encf(file_path, increase=10):
    print(f"Abriendo archivo: {file_path}")

    workbook = load_workbook(file_path)
    total_updated = 0
    sheet_updates = []

    for sheet_name in workbook.sheetnames:
        worksheet = workbook[sheet_name]
        header_row = next(worksheet.iter_rows(min_row=1, max_row=1), None)
        if not header_row:
            continue

        encf_column = None
        ncf_modificado_column = None
        for cell in header_row:
            header_name = str(cell.value).strip()
            if header_name == "ENCF":
                encf_column = cell.column
            elif header_name == "NCFModificado":
                ncf_modificado_column = cell.column

        if encf_column is None and ncf_modificado_column is None:
            continue

        updated_in_sheet = 0
        updated_encf = 0
        updated_ncf_modificado = 0
        for row in range(2, worksheet.max_row + 1):
            if encf_column is not None:
                cell = worksheet.cell(row=row, column=encf_column)
                new_value, changed = increment_encf_value(cell.value, increase)
                if changed:
                    cell.value = new_value
                    updated_in_sheet += 1
                    updated_encf += 1

            if ncf_modificado_column is not None:
                cell = worksheet.cell(row=row, column=ncf_modificado_column)
                new_value, changed = increment_encf_value(cell.value, increase)
                if changed:
                    cell.value = new_value
                    updated_in_sheet += 1
                    updated_ncf_modificado += 1

        sheet_updates.append((sheet_name, updated_encf, updated_ncf_modificado, updated_in_sheet))
        total_updated += updated_in_sheet

    if total_updated == 0:
        raise RuntimeError(
            "No se actualizo ningun valor ENCF. Verifique que el Excel tenga la columna ENCF con datos validos."
        )

    workbook.save(file_path)

    print(f"Aumento de {increase} aplicado correctamente en ENCF.")
    for sheet_name, updated_encf, updated_ncf_modificado, updated_in_sheet in sheet_updates:
        print(
            f"  Hoja {sheet_name}: {updated_in_sheet} cambio(s) "
            f"(ENCF={updated_encf}, NCFModificado={updated_ncf_modificado})."
        )
    print(f"Total actualizado: {total_updated}")

    return total_updated


if __name__ == "__main__":
    path = r"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\Documentos\Simulacion\130252181-20032026171029-Simulacion-BackUp.xlsx"
    if not os.path.exists(path):
        print(f"Archivo no encontrado: {path}")
        sys.exit(1)

    increase_val = 10
    if len(sys.argv) > 1:
        try:
            increase_val = int(sys.argv[1])
        except ValueError:
            print(f"Incremento invalido: {sys.argv[1]}")
            sys.exit(1)

    if increase_val < 1:
        print("El incremento debe ser mayor o igual a 1.")
        sys.exit(1)

    try:
        update_excel_encf(path, increase=increase_val)
    except Exception as exc:
        print(f"Error al actualizar Excel: {exc}")
        sys.exit(1)

    sys.exit(0)
