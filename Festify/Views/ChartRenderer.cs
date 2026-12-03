using Festify.Models;
using Guna.Charts.Interfaces;
using Guna.Charts.WinForms;

namespace Festify.Views;

//adapt report and dashboard chart descriptions
//to the datasets understood by the windows forms chart control
internal sealed class ChartRenderer : IDisposable
{
    private readonly GunaChart chart;
    private readonly IReadOnlyList<Color> doughnutColors;
    private readonly bool showSingleSeriesLegend;

    internal ChartRenderer(GunaChart chart, IReadOnlyList<Color>? doughnutColors = null,
        bool showSingleSeriesLegend = false)
    {
        this.chart = chart;
        //dashboard cards can pass a category palette
        //while the department chart uses the default one
        this.doughnutColors = doughnutColors ?? Theme.CrewDepartmentPalette;
        this.showSingleSeriesLegend = showSingleSeriesLegend;
        chart.Animation.Duration = 1;
        chart.Legend.LabelForeColor = Theme.Text;
        chart.Legend.LabelFont.Name = Theme.BodyFont.Name;
        chart.Legend.LabelFont.Size = 10;
        chart.XAxes.Ticks.ForeColor = chart.YAxes.Ticks.ForeColor = Theme.Muted;
        chart.ZAxes.Display = false; //each plot uses at most two coordinate axes
        chart.XAxes.Ticks.Font.Size = chart.YAxes.Ticks.Font.Size = 9;
        chart.XAxes.GridLines.Color = chart.YAxes.GridLines.Color = Theme.Border;
        chart.XAxes.GridLines.ZeroLineColor = chart.YAxes.GridLines.ZeroLineColor = Theme.Border;
    }

    internal void Render(ChartSpec? spec)
    {
        //release the previous datasets
        //before applying a new specification
        //so consecutive refreshes do not accumulate points
        ClearDatasets();
        //a doughnut uses colored slices and only cartesian
        //charts need visible numeric or category axes
        bool cartesian = spec != null && spec.Kind != ChartKind.Doughnut;
        chart.XAxes.Display = chart.YAxes.Display = cartesian;
        //show the legend when colors distinguish series
        //or when a card requests one for its doughnut
        chart.Legend.Display = spec?.Series.Count > 1 || (showSingleSeriesLegend && spec?.Kind == ChartKind.Doughnut);
        chart.XAxes.Ticks.BeginAtZero = chart.YAxes.Ticks.BeginAtZero = true;

        try
        {
            //a null specification deliberately leaves the dataset
            //collection empty and redraws the cleared chart
            if (spec != null)
                foreach (var series in spec.Series)
                    chart.Datasets.Add(CreateDataset(spec.Kind, series));
            chart.Update();
        }
        catch
        {
            //remove any datasets already attached during a failed
            //render so a partial chart does not stay visible
            ClearDatasets();
            throw;
        }
    }

    private static Color ColorFor(ChartColorKey key) => key switch
    {
        ChartColorKey.Performer => Theme.PerformerAccent,
        ChartColorKey.Crew => Theme.CrewAccent,
        ChartColorKey.PartTime => Theme.CrewPartTime,
        ChartColorKey.Vendor => Theme.VendorAccent,
        _ => Theme.Accent
    };

    //the chart control consumes floating point coordinates while
    //the service keeps money in decimal form for totals and exports
    private DatasetBase CreateDataset(ChartKind kind, ChartSeries series)
    {
        Color color = ColorFor(series.ColorKey);

        //choose the chart library's dataset type from the report
        //specification before translating its points
        DatasetBase dataset = kind switch
        {
            ChartKind.Doughnut => new GunaDoughnutDataset(),
            ChartKind.HorizontalBar => new GunaHorizontalBarDataset(),
            ChartKind.Bar => new GunaBarDataset(),
            ChartKind.Scatter => new GunaScatterDataset { BorderColor = color, FillColor = color, PointRadius = 5 },
            _ => throw new ArgumentOutOfRangeException(nameof(kind))
        };
        dataset.Label = series.Name; //the legend identifies the series by this label

        //use a common legend color for a series while
        //the doughnut itself can use a different color per slice
        dataset.LegendBoxFillColor = dataset.LegendBoxBorderColor = color;
        switch (dataset)
        {
            //each department or category gets its own slice color
            //while bars within a single series share a role color
            case GunaDoughnutDataset doughnut: doughnut.FillColors.AddRange(doughnutColors.ToArray()); break;
            case GunaHorizontalBarDataset horizontal: horizontal.FillColors.Add(color); break;
            case GunaBarDataset bar: bar.FillColors.Add(color); break;

            case GunaScatterDataset scatter:
                scatter.PointFillColors.Add(color); scatter.PointBorderColors.Add(color); break;
        }

        //each scatter observation contributes both coordinates,
        //even when another person has the same hours and pay
        //two people can share an x and y coordinate and still
        //represent two observations, so the renderer does not merge
        //them by position
        if (series is ScatterSeries coordinates && dataset is GunaScatterDataset scatterData)
        {
            foreach (var point in coordinates.Points)
                scatterData.DataPoints.Add(new ScatterPoint { X = (double)point.X, Y = (double)point.Y });
        }
        //bar and doughnut datasets use one label
        //and one numeric value per point
        else if (series is CategorySeries categories && dataset is IDataPointTypeIsLPoint categoryData)
        {
            for (int i = 0; i < categories.Points.Count; i++)
            {
                var point = categories.Points[i];
                categoryData.DataPoints.Add(new LPoint { Label = AxisLabel(point.Label, i), Y = (double)point.Value });
            }
        }
        return dataset;
    }

    //keep the identifying suffix visible
    //when shortening long axis labels
    private static string AxisLabel(string label, int index)
    {
        if (label.Length <= 24) return label; //short labels keep their original spelling
        //a long person label ends with its database id
        //for labels without an id, retain the position
        //so shortened labels can still be distinguished
        int identity = label.LastIndexOf(" (#", StringComparison.Ordinal);
        string suffix = identity >= 0 ? label[identity..] : $" [{index + 1}]";
        int prefix = Math.Max(1, 23 - suffix.Length); //reserve room for the ellipsis and identifying suffix
        return label[..prefix] + "…" + suffix;
    }

    private void ClearDatasets()
    {
        //keep references before clearing the chart's collection
        //so each replaced dataset can be disposed
        var old = chart.Datasets.Cast<DatasetBase>().ToArray();
        chart.Datasets.Clear();
        foreach (var dataset in old) dataset.Dispose();
    }

    public void Dispose() => ClearDatasets();
}
