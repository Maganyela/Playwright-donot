using ClosedXML.Excel;
using PlaywrightPom.Config;

namespace PlaywrightPom.Helpers;

/// <summary>
/// Loads TestData.xlsx once (thread-safe) into memory so parallel tests never
/// touch the file at the same time. Row 1 = headers, first column = Key.
/// </summary>
public static class ExcelData
{
    private static readonly Lazy<Dictionary<string, List<Dictionary<string, string>>>> Sheets = new(Load);

    private static Dictionary<string, List<Dictionary<string, string>>> Load()
    {
        var path = TestConfig.TestDataPath;
        if (!File.Exists(path))
            throw new FileNotFoundException($"Test data Excel file not found: {path}");

        // FileShare.ReadWrite so it still loads if Excel has the file open
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        using var wb = new XLWorkbook(stream);

        var result = new Dictionary<string, List<Dictionary<string, string>>>(StringComparer.OrdinalIgnoreCase);

        foreach (var ws in wb.Worksheets)
        {
            var used = ws.RangeUsed();
            if (used == null) continue;

            var headers = ws.Row(1).CellsUsed().ToDictionary(c => c.Address.ColumnNumber, c => c.GetString().Trim());
            var rows = new List<Dictionary<string, string>>();

            for (var r = 2; r <= used.LastRow().RowNumber(); r++)
            {
                var row = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
                foreach (var (col, header) in headers)
                    row[header] = ws.Cell(r, col).GetFormattedString().Trim();
                if (row.Values.Any(v => v.Length > 0)) rows.Add(row);
            }
            result[ws.Name] = rows;
        }
        return result;
    }

    public static Dictionary<string, string> GetRow(string sheet, string key)
    {
        if (!Sheets.Value.TryGetValue(sheet, out var rows))
            throw new KeyNotFoundException($"Sheet '{sheet}' not found in {TestConfig.TestDataPath}");

        return rows.FirstOrDefault(r => r.TryGetValue("Key", out var k) && k.Equals(key, StringComparison.OrdinalIgnoreCase))
               ?? throw new KeyNotFoundException($"Key '{key}' not found in sheet '{sheet}'");
    }
}
