import pandas as pd
import os

EXCEL_FILE = '130252181-17032026204438.xlsx'
df = pd.read_excel(EXCEL_FILE, sheet_name='ECF', dtype=str)

# Find E310000000008
doc_id = 'E310000000008'
row = df[df['ENCF'] == doc_id]

if row.empty:
    print(f"Document {doc_id} not found in Excel.")
else:
    print(f"Data for {doc_id}:")
    cols_to_check = [
        'MontoGravadoI2', 'MontoExento', 'ITBIS2', 'TotalITBIS2', 
        'MontoPeriodo', 'ValorPagar'
    ]
    for col in cols_to_check:
        val = row[col].values[0] if col in row.columns else "MISSING COLUMN"
        print(f"  {col}: {val}")
    
    # Check item columns (first item)
    item_cols = ['FechaElaboracion[1]', 'FechaVencimientoItem[1]']
    for col in item_cols:
        val = row[col].values[0] if col in row.columns else "MISSING COLUMN"
        print(f"  {col}: {val}")
