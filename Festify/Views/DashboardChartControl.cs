using Festify.Models;
using Guna.Charts.WinForms;

namespace Festify.Views;

//dashboard cards use the same chart renderer as reports
public sealed class DashboardChartControl : UserControl
{
    private readonly GunaChart chart = new() { Dock = DockStyle.Fill, BackColor = Theme.Surface };
    private readonly ChartRenderer renderer;
    private readonly Label empty = new() { Dock = DockStyle.Fill, Font = Theme.CaptionFont,
        ForeColor = Theme.Muted, TextAlign = ContentAlignment.MiddleCenter, BackColor = Theme.Surface };
    private readonly Label footer = new() { Dock = DockStyle.Bottom, Height = 20,
        Font = Theme.CaptionFont, ForeColor = Theme.Muted, TextAlign = ContentAlignment.MiddleCenter,
        BackColor = Theme.Surface };
    //the placeholder, empty label and chart occupy the same card
    //so its size stays stable as data arrives
    private readonly Panel skeleton = new() { Dock = DockStyle.Fill, BackColor = Theme.Surface };
    private readonly ChartKind kind;
    private readonly ChartColorKey color;
    private readonly string title;
    private bool hasData; //true when at least one value can be plotted
    private bool isLoading = true; //a newly created card is awaiting its first result

    //each card supplies its chart type and empty message
    //while sharing the same data and loading behaviour
    public DashboardChartControl(ChartKind kind, string title, ChartColorKey color, string emptyText,
        IReadOnlyList<Color>? colors = null)
    {
        this.kind = kind;
        this.title = title;
        this.color = color;
        BackColor = Theme.Surface;
        MinimumSize = new Size(240, 100);
        empty.Text = emptyText;
        renderer = new ChartRenderer(chart, colors, kind == ChartKind.Doughnut);
        //the chart starts behind its loading placeholder
        //because the first dashboard request is asynchronous
        Controls.Add(chart);
        Controls.Add(empty);
        Controls.Add(footer);
        Color skeletonColor = ColorTranslator.FromHtml("#E9EBF0");
        for (int row = 0; row < 3; row++)
            skeleton.Controls.Add(new Panel { BackColor = skeletonColor,
                Bounds = new Rectangle(18, 20 + row * 34, 180 - row * 25, 14) });
        Controls.Add(skeleton);
        chart.Visible = false;
        empty.Visible = false;
        footer.Visible = false;
        skeleton.BringToFront();
    }

    public GunaChart Chart => chart;

    //leaving the loading state reveals either the prepared
    //chart or its empty message based on the latest data
    public void SetLoading(bool loading)
    {
        isLoading = loading;
        skeleton.Visible = loading;
        chart.Visible = !loading && hasData;
        empty.Visible = !loading && !hasData;
        footer.Visible = !loading && footer.Text.Length > 0;
        //cover the previous plot during refresh even when there are
        //already drawable values from the previous request
        if (loading) skeleton.BringToFront();
    }

    public void SetData(IReadOnlyList<ChartPoint> values, string caption = "")
    {
        ArgumentNullException.ThrowIfNull(values);
        footer.Text = caption; //optional context such as the number of hidden genres
        //a department list may contain
        //real labels with all costs at zero
        //such a list has nothing to plot
        //even though it is not empty
        hasData = values.Any(point => point.Value > 0);
        chart.Visible = !isLoading && hasData;
        empty.Visible = !isLoading && !hasData;
        footer.Visible = !isLoading && caption.Length > 0;
        //pass through every point in a nonempty series
        //so zero values retain their category positions
        //a card with one positive department cost still renders the
        //other departments, including those with zero cost
        if (hasData)
            renderer.Render(new ChartSpec(kind, title,
                [new CategorySeries(title, color, values)]));
        else
            //clear the renderer as well as hiding the chart
            //so an earlier dataset cannot return on the next redraw
            renderer.Render(null);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) renderer.Dispose();
        base.Dispose(disposing);
    }
}
