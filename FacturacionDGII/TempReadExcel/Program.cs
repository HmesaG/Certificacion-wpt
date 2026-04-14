using System;
using System.Linq;
using ClosedXML.Excel;

namespace TempReadExcel
{
    class Program
    {
        static void Main(string[] args)
        {
            try 
            {
                string path = @"e:\Empresas\GMV\Proyectos Antigravity\Certificacion-wpt\130252181-12032026201746.xlsx";
                using (var workbook = new XLWorkbook(path))
                {
                    var worksheet = workbook.Worksheet(1);
                    var headerRow = worksheet.Row(1);
                    int colIndex = -1;
                    
                    foreach (var cell in headerRow.CellsUsed())
                    {
                        if (cell.GetString() == "DescripcionDescuentooRecargo[1]")
                        {
                            colIndex = cell.Address.ColumnNumber;
                            break;
                        }
                    }

                    if (colIndex == -1)
                    {
                        Console.WriteLine("Column DescripcionDescuentooRecargo[1] not found.");
                        return;
                    }

                    Console.WriteLine($"Searching in column {colIndex}...");
                    var lastRow = worksheet.LastRowUsed().RowNumber();
                    for (int i = 2; i <= lastRow; i++)
                    {
                        var val = worksheet.Cell(i, colIndex).GetString();
                        if (!string.IsNullOrEmpty(val) && val != "#e")
                        {
                            Console.WriteLine($"Row {i} has discount: {val}");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error: {ex.Message}");
            }
        }
    }
}
