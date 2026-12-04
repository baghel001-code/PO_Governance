using ClosedXML.Excel;
using Domain.Entities.Response;

namespace Admin.Services.Platform
{
    /// <summary>"Excel = what is on screen": one sheet with a bold, frozen header row (SAP Interface, MRA Queues).</summary>
    public static class XlsxSheet
    {
        public const string ContentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";

        public static ApiFileResponse Build(string fileName, string sheet, IReadOnlyList<string> head, IEnumerable<object?[]> rows)
        {
            using var wb = new XLWorkbook();
            var ws = wb.AddWorksheet(sheet.Length > 31 ? sheet[..31] : sheet);
            for (var i = 0; i < head.Count; i++)
            {
                ws.Cell(1, i + 1).Value = head[i];
                ws.Cell(1, i + 1).Style.Font.Bold = true;
            }
            var r = 2;
            foreach (var v in rows)
            {
                for (var i = 0; i < v.Length; i++) ws.Cell(r, i + 1).Value = XLCellValue.FromObject(v[i]);
                r++;
            }
            ws.SheetView.FreezeRows(1);
            ws.Columns().AdjustToContents(1, Math.Min(r, 200));
            using var ms = new MemoryStream();
            wb.SaveAs(ms);
            return new ApiFileResponse { FileName = fileName, ContentType = ContentType, FileBytes = ms.ToArray() };
        }
    }
}
