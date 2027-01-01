using ClosedXML.Excel;

namespace QLDKMH.BUS;

/// <summary>Writes one table to an .xlsx workbook.</summary>
public static class ExcelBUS
{
    public static byte[] Xuat(string tenSheet, string[] tieuDe, IEnumerable<object?[]> dong)
    {
        using var wb = new XLWorkbook();
        var ws = wb.AddWorksheet(tenSheet);
        var r = 1;
        foreach (var row in dong.Prepend(tieuDe))
        {
            for (var c = 0; c < row.Length; c++)
                ws.Cell(r, c + 1).Value = XLCellValue.FromObject(row[c]); // text stays text, never a formula
            r++;
        }
        ws.Row(1).Style.Font.Bold = true;
        ws.SheetView.FreezeRows(1);
        ws.Columns().AdjustToContents();

        using var ms = new MemoryStream();
        wb.SaveAs(ms);
        return ms.ToArray();
    }
}
