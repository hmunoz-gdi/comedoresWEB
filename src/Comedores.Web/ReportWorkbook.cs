using System.Globalization;
using System.IO.Compression;
using System.Xml;
using System.Xml.Linq;

namespace Comedores.Web;

// Libro institucional: resumen por comedor y detalle agrupado sin perder horas históricas.
public static class ReportWorkbook
{
    static readonly XNamespace S = "http://schemas.openxmlformats.org/spreadsheetml/2006/main";
    static readonly XNamespace R = "http://schemas.openxmlformats.org/officeDocument/2006/relationships";
    static readonly XNamespace P = "http://schemas.openxmlformats.org/package/2006/relationships";
    static XElement E(string name, params object[] content) => new(S + name, content);
    static XAttribute A(string name, object value) => new(name, value);
    static string Column(int n) { var value = ""; for (n++; n > 0; n = (n - 1) / 26) value = (char)('A' + (n - 1) % 26) + value; return value; }
    static string Number(int n) => n.ToString(CultureInfo.InvariantCulture);

    public static byte[] Build(IEnumerable<Consumption> source, DateOnly? from = null, DateOnly? to = null)
    {
        var rows = source.Where(c => !c.IsCancelled).OrderBy(c => c.Employee.Number, StringComparer.Ordinal)
            .ThenBy(c => c.ServiceDate).ThenBy(c => c.DiningRoom.Name, StringComparer.Ordinal).ThenBy(c => c.OccurredAt).ThenBy(c => c.Id).ToList();
        var detail = ReportCsv.Rows(rows, true);
        var totals = SummaryRows(rows);
        var start = from ?? (rows.Count > 0 ? rows.Min(c => c.ServiceDate) : (DateOnly?)null);
        var end = to ?? (rows.Count > 0 ? rows.Max(c => c.ServiceDate) : (DateOnly?)null);
        string Date(DateOnly? d) => d?.ToString("dd/MM/yyyy", CultureInfo.InvariantCulture) ?? "—";
        var period = $"Periodo del archivo: {Date(start)} al {Date(end)}";
        using var stream = new MemoryStream();
        using (var zip = new ZipArchive(stream, ZipArchiveMode.Create, true))
        {
            void Part(string path, XElement xml) { using var output = zip.CreateEntry(path).Open(); new XDocument(new XDeclaration("1.0", "utf-8", null), xml).Save(output); }
            XElement Rel(string id, string type, string target) => new(P + "Relationship", A("Id", id), A("Type", R.NamespaceName + "/" + type), A("Target", target));
            XNamespace ct = "http://schemas.openxmlformats.org/package/2006/content-types";
            XElement Override(string path, string type) => new(ct + "Override", A("PartName", path), A("ContentType", "application/vnd.openxmlformats-officedocument.spreadsheetml." + type + "+xml"));
            Part("[Content_Types].xml", new XElement(ct + "Types",
                new XElement(ct + "Default", A("Extension", "rels"), A("ContentType", "application/vnd.openxmlformats-package.relationships+xml")),
                new XElement(ct + "Default", A("Extension", "xml"), A("ContentType", "application/xml")),
                Override("/xl/workbook.xml", "sheet.main"), Override("/xl/styles.xml", "styles"),
                Override("/xl/worksheets/sheet1.xml", "worksheet"), Override("/xl/worksheets/sheet2.xml", "worksheet"), Override("/xl/tables/table1.xml", "table")));
            Part("_rels/.rels", new XElement(P + "Relationships", Rel("rId1", "officeDocument", "xl/workbook.xml")));
            Part("xl/workbook.xml", E("workbook", E("sheets", E("sheet", A("name", "Resumen"), A("sheetId", 1), new XAttribute(R + "id", "rId1")), E("sheet", A("name", "Detalle"), A("sheetId", 2), new XAttribute(R + "id", "rId2")))));
            Part("xl/_rels/workbook.xml.rels", new XElement(P + "Relationships", Rel("rId1", "worksheet", "worksheets/sheet1.xml"), Rel("rId2", "worksheet", "worksheets/sheet2.xml"), Rel("rId3", "styles", "styles.xml")));
            Part("xl/styles.xml", Styles());
            Part("xl/worksheets/sheet1.xml", Worksheet(totals, "COMEDORES | Resumen de consumos", period,
                "Adicionales y servicios para llevar son subconjuntos de los servicios; no se suman nuevamente. Registros: filas de la hoja Detalle.", false));
            Part("xl/worksheets/sheet2.xml", Worksheet(detail, "COMEDORES | Registro detallado", $"{period} · {detail.Count - 1:N0} registros · Horarios múltiples conservados como texto", "", true));
            var last = Math.Max(5, detail.Count + 3);
            Part("xl/worksheets/_rels/sheet2.xml.rels", new XElement(P + "Relationships", Rel("rId1", "table", "../tables/table1.xml")));
            Part("xl/tables/table1.xml", E("table", A("id", 1), A("name", "DetalleConsumos"), A("displayName", "DetalleConsumos"), A("ref", $"A4:{Column(detail[0].Length - 1)}{last}"), A("totalsRowShown", 0),
                E("autoFilter", A("ref", $"A4:{Column(detail[0].Length - 1)}{last}")),
                E("tableColumns", A("count", detail[0].Length), detail[0].Select((h, i) => E("tableColumn", A("id", i + 1), A("name", h)))),
                E("tableStyleInfo", A("name", "TableStyleMedium2"), A("showFirstColumn", 0), A("showLastColumn", 0), A("showRowStripes", 1), A("showColumnStripes", 0))));
        }
        return stream.ToArray();
    }

    public static List<string[]> SummaryRows(IEnumerable<Consumption> source)
    {
        var rows = source.Where(c => !c.IsCancelled).ToList();
        var headers = new[] { "Comedor", "Registros", "Desayunos", "Comidas", "Cenas", "Adicionales", "Para llevar" };
        var totals = new List<string[]> { headers };
        foreach (var room in rows.GroupBy(c => c.DiningRoomId).OrderBy(g => g.First().DiningRoom.Name, StringComparer.Ordinal))
        {
            var count = room.GroupBy(c => new { c.EmployeeId, c.ServiceDate, c.DiningRoomId, c.SpecialShift, c.CollectedByNumber }).Count();
            totals.Add([room.First().DiningRoom.Name, Number(count), Number(room.Count(c => c.Type == "DYN")), Number(room.Count(c => c.Type == "COM")), Number(room.Count(c => c.Type == "CEN")), Number(room.Count(c => c.DailySequence > 1)), Number(room.Count(c => c.IsTakeaway))]);
        }
        totals.Add(["TOTAL GENERAL", Number(rows.GroupBy(c => new { c.EmployeeId, c.ServiceDate, c.DiningRoomId, c.SpecialShift, c.CollectedByNumber }).Count()), Number(rows.Count(c => c.Type == "DYN")), Number(rows.Count(c => c.Type == "COM")), Number(rows.Count(c => c.Type == "CEN")), Number(rows.Count(c => c.DailySequence > 1)), Number(rows.Count(c => c.IsTakeaway))]);
        return totals;
    }

    static XElement Worksheet(List<string[]> values, string title, string subtitle, string note, bool detail)
    {
        var width = values[0].Length;
        XElement Cell(int row, int col, string value, int style, bool numeric = false)
        {
            var cell = E("c", A("r", Column(col) + row), A("s", style));
            if (numeric && int.TryParse(value, out var n)) cell.Add(E("v", n));
            else cell.Add(A("t", "inlineStr"), E("is", E("t", new XAttribute(XNamespace.Xml + "space", "preserve"), new string(value.Where(XmlConvert.IsXmlChar).ToArray()))));
            return cell;
        }
        var data = E("sheetData", E("row", A("r", 1), A("ht", 32), A("customHeight", 1), Cell(1, 0, title, 1)), E("row", A("r", 2), Cell(2, 0, subtitle, 0)));
        var numbers = new[] { "Desayunos", "Comidas", "Cenas", "Adicionales", "Servicios para llevar" };
        for (var i = 0; i < values.Count; i++)
        {
            var total = !detail && i == values.Count - 1;
            var row = E("row", A("r", i + 4));
            if (i == 0 || total) row.Add(A("ht", 32), A("customHeight", 1));
            row.Add(values[i].Select((v, j) => Cell(i + 4, j, v, i == 0 ? 2 : total ? (j == 0 ? 2 : 4) : (detail ? numbers.Contains(values[0][j]) : j > 0) ? 3 : 0, i > 0 && (detail ? numbers.Contains(values[0][j]) : j > 0))));
            data.Add(row);
        }
        if (detail && values.Count == 1) data.Add(E("row", A("r", 5), Enumerable.Range(0, width).Select(j => Cell(5, j, "", 0))));
        if (!detail) data.Add(E("row", A("r", values.Count + 6), Cell(values.Count + 6, 0, note, 0)));
        var last = Math.Max(5, values.Count + 3);
        var result = E("worksheet", E("dimension", A("ref", $"A1:{Column(width - 1)}{(detail ? last : values.Count + 6)}")),
            E("sheetViews", E("sheetView", A("workbookViewId", 0), E("pane", A("ySplit", 4), A("topLeftCell", "A5"), A("activePane", "bottomLeft"), A("state", "frozen")))),
            E("sheetFormatPr", A("defaultRowHeight", 18)),
            E("cols", values[0].Select((h, i) => E("col", A("min", i + 1), A("max", i + 1), A("width", h == "Nombre" || h == "Puesto" || h == "Responsable de entrega" ? 40 : h.Contains("captura") ? 42 : h.Contains("Horas") ? 28 : !detail && i == 0 ? 28 : 20), A("customWidth", 1)))), data);
        result.Add(E("mergeCells", A("count", detail ? 2 : 3), E("mergeCell", A("ref", $"A1:{Column(width - 1)}1")), E("mergeCell", A("ref", $"A2:{Column(width - 1)}2")), detail ? null! : E("mergeCell", A("ref", $"A{values.Count + 6}:{Column(width - 1)}{values.Count + 6}"))),
            E("pageMargins", A("left", 0.25), A("right", 0.25), A("top", 0.5), A("bottom", 0.5), A("header", 0.2), A("footer", 0.2)),
            E("pageSetup", A("orientation", "landscape"), A("paperSize", 9), A("fitToWidth", 1), A("fitToHeight", 0)));
        if (detail) result.Add(E("tableParts", A("count", 1), E("tablePart", new XAttribute(R + "id", "rId1"))));
        return result;
    }

    static XElement Styles()
    {
        XElement Font(bool bold, string color, int size) => E("font", bold ? E("b") : null!, E("sz", A("val", size)), E("color", A("rgb", color)), E("name", A("val", "Calibri")));
        XElement Fill(string color) => E("fill", E("patternFill", A("patternType", "solid"), E("fgColor", A("rgb", color)), E("bgColor", A("indexed", 64))));
        XElement Format(int font, int fill, bool numeric = false) => E("xf", A("numFmtId", numeric ? 3 : 0), A("fontId", font), A("fillId", fill), A("borderId", 0), A("xfId", 0), A("applyFont", 1), A("applyFill", 1), A("applyAlignment", 1), A("applyNumberFormat", 1), E("alignment", A("vertical", "center"), A("wrapText", 1)));
        return E("styleSheet", E("fonts", A("count", 3), Font(false, "FF16374D", 11), Font(true, "FFFFFFFF", 16), Font(true, "FFFFFFFF", 11)),
            E("fills", A("count", 4), E("fill", E("patternFill", A("patternType", "none"))), E("fill", E("patternFill", A("patternType", "gray125"))), Fill("FF193B51"), Fill("FF1A6C73")),
            E("borders", A("count", 1), E("border", E("left"), E("right"), E("top"), E("bottom"), E("diagonal"))),
            E("cellStyleXfs", A("count", 1), E("xf", A("numFmtId", 0), A("fontId", 0), A("fillId", 0), A("borderId", 0))),
            E("cellXfs", A("count", 5), Format(0, 0), Format(1, 2), Format(2, 3), Format(0, 0, true), Format(2, 3, true)),
            E("cellStyles", A("count", 1), E("cellStyle", A("name", "Normal"), A("xfId", 0), A("builtinId", 0))));
    }
}
