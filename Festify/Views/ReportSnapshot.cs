using Festify.Models;
using Festify.Services;

namespace Festify.Views;

//a metric keeps its numeric value and its screen format together
//so the view can render a consistent card
public sealed record ReportMetric(string Label, decimal Value, string Caption, string Format = "N2");
public enum ChartKind { Doughnut, HorizontalBar, Bar, Scatter }
public enum ChartColorKey { Performer, Crew, PartTime, Vendor }
public sealed record ScatterValue(string Label, decimal X, decimal Y);
//category charts use labels and values while pay versus
//hours needs a pair of numeric coordinates per person
public abstract record ChartSeries(string Name, ChartColorKey ColorKey);
public sealed record CategorySeries(string Name, ChartColorKey ColorKey, IReadOnlyList<ChartPoint> Points)
    : ChartSeries(Name, ColorKey);
public sealed record ScatterSeries(string Name, ChartColorKey ColorKey, IReadOnlyList<ScatterValue> Points)
    : ChartSeries(Name, ColorKey);
//each chart carries its own axis titles
//because fees, hours and rates have different units
public sealed record ChartSpec(ChartKind Kind, string Title, IReadOnlyList<ChartSeries> Series,
    string XTitle = "", string YTitle = "");

//the grid and csv export share the same rows and column order
public sealed record ReportSnapshot(
    ReportKind Kind,
    IReadOnlyList<string> Columns,
    IReadOnlyList<IReadOnlyList<object>> Rows,
    string Summary)
{
    public string Question { get; init; } = ""; //the operational question shown above the charts
    public string Takeaway { get; init; } = "No data yet"; //short interpretation displayed beneath the charts
    public IReadOnlyList<ReportMetric> Metrics { get; init; } = Array.Empty<ReportMetric>();
    public IReadOnlyList<ChartSpec> Charts { get; init; } = Array.Empty<ChartSpec>();

    //keep decimal cells numeric until export
    //and use the grid's formatter when producing the final text
    public void ExportCsv(string path) => CsvExport.Write(path, Columns,
        Rows.Select(row => (IReadOnlyList<string>)row.Select(CellText).ToArray()));

    //format decimals consistently across
    //display languages and csv exports
    //for example, a whole-unit fee appears with two decimal places
    //in both the csv and the table even if the input was typed
    //without a fraction
    public static string CellText(object value) => value is decimal number
        ? number.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture)
        : Convert.ToString(value, System.Globalization.CultureInfo.InvariantCulture) ?? "";
}
