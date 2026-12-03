using Festify.Models;
using Guna.Charts.WinForms;
using Guna.UI2.WinForms;

namespace Festify.Views;

//render a calculated report snapshot and raise requests
//when the user selects another report or exports the current one
public sealed class ReportView : UserControl
{
    //the selector positions correspond to these report kinds
    //so visible labels can be more descriptive
    private static readonly ReportKind[] AvailableReports = { ReportKind.BudgetOverview, ReportKind.PayVsHours };
    private readonly Guna2ComboBox selector = new();
    private readonly Guna2Button exportButton = new() { Text = "Export CSV", Enabled = false };
    private readonly Guna2Button tableToggle = new() { Text = "▸  Data table", TextAlign = HorizontalAlignment.Left };
    private readonly Guna2DataGridView grid = new();
    private readonly Label status = TextLabel("Select a report.");
    private readonly Label question = TextLabel("Where does the money go?", true);
    private readonly Label takeaway = TextLabel("");
    private readonly GunaChart chart = new();
    private readonly GunaChart secondaryChart = new();
    private readonly ChartRenderer primaryRenderer;
    private readonly ChartRenderer secondaryRenderer;
    private readonly Label chartHeading = TextLabel("", true), secondaryHeading = TextLabel("", true);
    private readonly Label primaryX = TextLabel(""), primaryY = TextLabel("");
    private readonly Label secondaryX = TextLabel(""), secondaryY = TextLabel("");
    private readonly TableLayoutPanel metrics = new() { Dock = DockStyle.Fill, RowCount = 1, Margin = Padding.Empty };
    private readonly TableLayoutPanel charts = new() { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1, Margin = Padding.Empty };
    private readonly TableLayoutPanel page = new() { Dock = DockStyle.Top, ColumnCount = 1, RowCount = 7, Margin = Padding.Empty };
    private readonly Guna2Panel secondaryCard;
    private readonly Guna2Panel tableCard;
    //distinguish programmatic selection from a user's
    //selection to avoid requesting a report while rendering it
    private bool selecting, tableExpanded;
    private int rowCount; //used by the table toggle even when the table is hidden

    public event EventHandler? ReportSelected;
    public event EventHandler? ExportRequested;
    public ReportKind SelectedKind => AvailableReports[Math.Max(0, selector.SelectedIndex)];

    public ReportView()
    {
        Name = "ReportView";
        DoubleBuffered = true;
        BackColor = Theme.Page;
        Padding = new Padding(Theme.PagePadding, 12, Theme.PagePadding, 10);
        Font = Theme.BodyFont;
        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = false;
        //each plot owns a renderer so changing between a one-chart
        //and two-chart report can clear unused datasets
        primaryRenderer = new ChartRenderer(chart);
        secondaryRenderer = new ChartRenderer(secondaryChart);

        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (float height in new[] { 78F, 100F, 260F, 76F, 38F, 0F, 42F })
            page.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        var toolbar = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 2, Margin = Padding.Empty };
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132));
        toolbar.RowStyles.Add(new RowStyle(SizeType.Absolute, 44));
        toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        selector.Dock = exportButton.Dock = DockStyle.Fill;
        selector.Margin = new Padding(4, 0, 16, 6);
        exportButton.Margin = new Padding(0, 0, 4, 6);
        Theme.Combo(selector);
        selector.AccessibleName = "Report type";
        //populate and select the initial item before subscribing
        //so construction does not request a load
        selector.Items.AddRange(new object[] { "Budget overview", "Pay vs hours" });
        selector.SelectedIndex = 0; //the first report is the budget overview
        selector.SelectedIndexChanged += (_, e) => { if (!selecting) ReportSelected?.Invoke(this, e); };
        Theme.Button(exportButton, ButtonKind.Primary);
        exportButton.Click += (_, e) => ExportRequested?.Invoke(this, e);
        toolbar.Controls.Add(selector, 0, 0);
        toolbar.Controls.Add(exportButton, 1, 0);
        question.Margin = new Padding(4, 0, 4, 4);
        toolbar.Controls.Add(question, 0, 1);
        toolbar.SetColumnSpan(question, 2);
        page.Controls.Add(toolbar, 0, 0);
        metrics.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.Controls.Add(metrics, 0, 1);

        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        charts.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        //reserve a second plot for the budget breakdown
        //and let a single scatter plot use the entire row
        charts.Controls.Add(ChartCard(chart, chartHeading, primaryX, primaryY), 0, 0);
        secondaryCard = ChartCard(secondaryChart, secondaryHeading, secondaryX, secondaryY);
        charts.Controls.Add(secondaryCard, 1, 0);
        page.Controls.Add(charts, 0, 2);

        var callout = Card(takeaway, TextLabel("Key takeaway", true));
        callout.FillColor = Theme.AccentTint;
        callout.Padding = new Padding(12, 5, 12, 5);
        foreach (Control child in callout.Controls) child.BackColor = Theme.AccentTint;
        takeaway.ForeColor = Theme.Text;
        takeaway.TextAlign = ContentAlignment.TopLeft;
        page.Controls.Add(callout, 0, 3);
        Theme.Button(tableToggle);
        tableToggle.Dock = DockStyle.Fill;
        tableToggle.Margin = new Padding(4, 0, 4, 0);
        tableToggle.AccessibleName = "Expand or collapse data table";
        //expanding the data table reveals the exact
        //observation rows behind the metrics and charts
        tableToggle.Click += (_, _) => SetTableExpanded(!tableExpanded);
        page.Controls.Add(tableToggle, 0, 4);
        grid.Dock = DockStyle.Fill;
        Theme.Grid(grid);
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
        tableCard = Card(grid);
        tableCard.Visible = false; //start with the summary and charts visible
        page.Controls.Add(tableCard, 0, 5);
        status.Margin = new Padding(4, 4, 4, 0);
        page.Controls.Add(status, 0, 6);
        Controls.Add(page);
        SizeChanged += (_, _) => ResizePage();
        ResizePage();
    }

    private void ResizePage()
    {
        //leave room for rounding so the scrollbar
        //does not repeatedly appear and disappear
        float chartHeight = Math.Clamp(ClientSize.Height - Padding.Vertical - 338, 256, 340);
        page.RowStyles[2].Height = chartHeight;
        page.Height = (int)page.RowStyles.Cast<RowStyle>().Sum(r => r.Height);
    }

    private void SetTableExpanded(bool expanded)
    {
        //clear the old scroll area when collapsing the panel
        tableExpanded = expanded;
        AutoScroll = expanded;
        tableCard.Visible = expanded;
        //collapse the table by removing its row height
        //so the summary stays close to the charts
        page.RowStyles[5].Height = expanded ? 240 : 0;
        tableToggle.Text = $"{(expanded ? "▾" : "▸")}  Data table · {rowCount:N0} rows";
        ResizePage();
    }

    private static Label TextLabel(string text, bool bold = false) => new()
    {
        Text = text, Dock = DockStyle.Fill, AutoEllipsis = true,
        Font = bold ? Theme.BodyBoldFont : Theme.CaptionFont,
        ForeColor = bold ? Theme.Text : Theme.Muted, TextAlign = ContentAlignment.MiddleLeft
    };

    private static Guna2Panel Card(Control content, Label? heading = null)
    {
        var card = new Guna2Panel { Dock = DockStyle.Fill, Padding = new Padding(12), Margin = new Padding(4, 4, 4, 8) };
        Theme.Card(card, shadow: false);
        content.BackColor = Theme.Surface;
        card.Controls.Add(content);
        if (heading != null)
        {
            heading.BackColor = Theme.Surface;
            heading.Dock = DockStyle.Top;
            heading.Height = 24;
            card.Controls.Add(heading);
        }
        return card;
    }

    private static Guna2Panel ChartCard(GunaChart plot, Label heading, Label xTitle, Label yTitle)
    {
        var content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
        //place the axis titles beside the chart
        //because the chart axes lack title fields
        xTitle.Dock = DockStyle.Bottom;
        xTitle.Height = 18;
        xTitle.TextAlign = ContentAlignment.MiddleCenter;
        yTitle.Dock = DockStyle.Top;
        yTitle.Height = 18;
        //cap the plot size inside its host while allowing
        //the surrounding card to resize with the window
        content.Controls.Add(Theme.ChartHost(plot, 820, 280));
        content.Controls.Add(xTitle);
        content.Controls.Add(yTitle);
        return Card(content, heading);
    }

    public void SelectReport(ReportKind kind)
    {
        //suppress selection events
        //while restoring the report choice
        //report names are display text and can vary independently
        int index = Array.IndexOf(AvailableReports, kind);
        //an unsupported kind cannot select a different report by
        //accident
        if (index < 0) throw new ArgumentOutOfRangeException(nameof(kind));
        selecting = true;
        try { selector.SelectedIndex = index; }
        finally { selecting = false; }
    }

    public void ShowStatus(string message, bool error = false)
    {
        status.Text = message;
        status.ForeColor = error ? Theme.Danger : Theme.Muted;
    }

    //the controller disables this action as soon
    //as the next load starts so the previous result
    //cannot be exported under a new report choice
    internal void DisableExport() => exportButton.Enabled = false;

    public void ShowReport(ReportSnapshot snapshot)
    {
        SuspendLayout();
        metrics.SuspendLayout();
        try
        {
            //update all report regions from this snapshot so
            //the selected report, its figures and its table agree
            SelectReport(snapshot.Kind);
            question.Text = snapshot.Question;
            //dispose the previous metric cards
            //because switching reports replaces
            //their controls as well as their values
            foreach (Control old in metrics.Controls.Cast<Control>().ToArray()) old.Dispose();
            metrics.ColumnStyles.Clear(); //the new report defines how many metric cards share the row
            metrics.ColumnCount = snapshot.Metrics.Count;
            for (int i = 0; i < snapshot.Metrics.Count; i++)
            {
                metrics.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F / snapshot.Metrics.Count));
                var metric = snapshot.Metrics[i];
                //the report supplies the numeric format, label
                //and unit caption for each metric
                var value = TextLabel(metric.Value.ToString(metric.Format), true);
                value.Font = Theme.TitleFont;
                value.ForeColor = Theme.Accent;
                var content = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
                var caption = TextLabel(metric.Caption);
                caption.Dock = DockStyle.Bottom;
                caption.Height = 21;
                content.Controls.Add(value);
                content.Controls.Add(caption);
                var card = Card(content, TextLabel(metric.Label));
                card.Padding = new Padding(12, 4, 12, 4);
                metrics.Controls.Add(card, i, 0);
            }
            //rebuild the table because budget rows
            //and pay rows have different column meanings
            grid.Rows.Clear();
            //preserve the same row order in the grid
            //and the exported file
            grid.Columns.Clear();
            //build columns even for a report with no rows so the
            //table can still identify the fields that would be
            //exported
            foreach (string heading in snapshot.Columns)
                grid.Columns.Add(new DataGridViewTextBoxColumn { Name = heading, HeaderText = heading,
                    MinimumWidth = heading == "ID" ? 50 : 110, FillWeight = heading == "ID" ? 40 : 100,
                    SortMode = DataGridViewColumnSortMode.NotSortable });
            //use the same cell conversion as csv export
            //so a displayed decimal can be compared
            //directly with its exported value
            foreach (var row in snapshot.Rows) grid.Rows.Add(row.Select(ReportSnapshot.CellText).Cast<object>().ToArray());
            grid.ClearSelection(); //opening a report does not imply selecting an observation
            rowCount = snapshot.Rows.Count;
            //preserve the user's expanded or collapsed choice
            //while updating the new report's row count
            //the row count in the toggle still updates when the
            //data table is hidden, so a user can see whether there
            //are any detail records before opening it
            SetTableExpanded(tableExpanded);
            primaryRenderer.Render(snapshot.Charts.FirstOrDefault());
            secondaryRenderer.Render(snapshot.Charts.ElementAtOrDefault(1));
            SetChartTitles(snapshot.Charts.FirstOrDefault(), chartHeading, primaryX, primaryY);
            //when switching from a budget report to pay versus
            //hours, passing an absent second chart also clears its
            //previous axis text
            SetChartTitles(snapshot.Charts.ElementAtOrDefault(1), secondaryHeading, secondaryX, secondaryY);
            //give both budget plots equal space and let the pay
            //report's scatter plot fill the row on its own
            bool twoCharts = snapshot.Charts.Count > 1;
            secondaryCard.Visible = twoCharts;
            charts.ColumnStyles[0].Width = twoCharts ? 50 : 100;
            charts.ColumnStyles[1].Width = twoCharts ? 50 : 0;
            takeaway.Text = snapshot.Takeaway;
            ShowStatus(snapshot.Summary);
        }
        finally { metrics.ResumeLayout(true); ResumeLayout(true); }
        //enable export only after the table has finished rendering
        exportButton.Enabled = true;
    }

    private static void SetChartTitles(ChartSpec? spec, Label heading, Label xTitle, Label yTitle)
    {
        //hide absent axis captions so a chart never
        //inherits the labels of the previous chart
        heading.Text = spec?.Title ?? "";
        xTitle.Text = string.IsNullOrEmpty(spec?.XTitle) ? "" : "X · " + spec.XTitle;
        yTitle.Text = string.IsNullOrEmpty(spec?.YTitle) ? "" : "Y · " + spec.YTitle;
        xTitle.Visible = xTitle.Text.Length > 0;
        yTitle.Visible = yTitle.Text.Length > 0;
    }

    //clear the table, metrics
    //and both renderers together when loading fails
    //clearing only the status would leave old
    //figures under the newly selected report
    public void ClearReport()
    {
        DisableExport();
        SuspendLayout();
        metrics.SuspendLayout();
        try
        {
            grid.Rows.Clear();
            grid.Columns.Clear();
            primaryRenderer.Render(null);
            secondaryRenderer.Render(null);
            foreach (Control old in metrics.Controls.Cast<Control>().ToArray()) old.Dispose();
            question.Text = "";
            takeaway.Text = "No data yet";
            SetChartTitles(null, chartHeading, primaryX, primaryY);
            SetChartTitles(null, secondaryHeading, secondaryX, secondaryY);
            secondaryCard.Visible = false;
            charts.ColumnStyles[0].Width = 100;
            charts.ColumnStyles[1].Width = 0;
            //reset the count and collapse the table
            //so an unavailable report cannot show an old row count
            rowCount = 0;
            SetTableExpanded(false); //discard the previous report's expanded state on failure
        }
        finally { metrics.ResumeLayout(true); ResumeLayout(true); }
    }

    public string? ChooseCsvPath()
    {
        using var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", DefaultExt = "csv",
            AddExtension = true, FileName = $"festify-{SelectedKind}.csv" };
        return dialog.ShowDialog(FindForm()) == DialogResult.OK ? dialog.FileName : null;
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing) { primaryRenderer.Dispose(); secondaryRenderer.Dispose(); }
        base.Dispose(disposing);
    }
}
