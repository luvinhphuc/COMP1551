using System.Text;

namespace Festify.Services;

//both export paths supply their own columns
//and rows and share these csv escaping rules
internal static class CsvExport
{
    internal static void Write(string path, IReadOnlyList<string> columns, IEnumerable<IReadOnlyList<string>> rows)
    {
        if (string.IsNullOrWhiteSpace(path)) throw new ArgumentException("Choose a CSV file.");
        //write the header through the same encoder as the data
        //the utf-8 byte order mark helps spreadsheet
        //readers recognize accented names
        File.WriteAllLines(path, new[] { Line(columns) }.Concat(rows.Select(Line)), new UTF8Encoding(true));
    }

    //a business name containing a comma still
    //belongs in one column, and a line break
    //in a field must remain inside that field
    private static string Line(IEnumerable<string> cells) => string.Join(",", cells.Select(cell =>
    {
        //prefix formula-like text with an apostrophe
        //while preserving negative numbers as numeric cells
        if (cell.TrimStart().StartsWith('=') || cell.TrimStart().StartsWith('+') ||
            cell.TrimStart().StartsWith('@') || (cell.TrimStart().StartsWith('-') &&
            !decimal.TryParse(cell, System.Globalization.NumberStyles.Number, System.Globalization.CultureInfo.InvariantCulture, out _)))
            //a leading minus can introduce a formula or a genuine
            //amount, so the preceding test checks whether the
            //entire cell parses as a number
            cell = "'" + cell;
        //enclose cells containing a comma,
        //quote or line break in double quotes
        //doubling an embedded quote keeps it inside
        //the same cell when the file is read back
        return cell.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0 ? "\"" + cell.Replace("\"", "\"\"") + "\"" : cell;
    }));
}
