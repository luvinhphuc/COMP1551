using Festify.Models;
using Guna.UI2.WinForms;

namespace Festify.Views;

public partial class DashboardView : UserControl
{
    private readonly DashboardChartControl crewCostBars;
    private readonly DashboardChartControl genreColumns;
    private readonly DashboardChartControl categoryDonut;

    //retain the loaded snapshot so leaving the loading
    //state can restore the count or empty message
    private DashboardSnapshot? currentSnapshot;
    //the animated image reads later frames from this stream
    private Stream? musicalNoteStream;
    private Image? musicalNoteImage;

    //the dashboard supplies the chosen role and lets
    //its controller decide whether to open the list or editor
    public event EventHandler? RefreshRequested;
    public event Action<string>? ViewRoleRequested;
    public event Action<string>? AddRoleRequested;

    public DashboardView()
    {
        InitializeComponent();
        int numberHeight = totalPeople.Font.Height;
        page.RowStyles[1].Height = Math.Max(64, numberHeight + 6);
        totalPeople.MinimumSize = new Size(totalPeople.MinimumSize.Width, numberHeight);
        peopleCaption.MinimumSize = new Size(peopleCaption.MinimumSize.Width, numberHeight);
        totalPeopleSkeleton.Height = numberHeight - 12;
        ResizePage();
        SizeChanged += (_, _) => ResizePage();

        Theme.Button(refreshButton);
        StyleQuickAdd(addPerformerButton, "Performer");
        StyleQuickAdd(addCrewButton, "Crew");
        StyleQuickAdd(addVendorButton, "Vendor");
        crewCostBars = new DashboardChartControl(ChartKind.HorizontalBar, "Weekly crew cost",
            ChartColorKey.Crew, "No crew costs yet.") { Name = "crewCostBars" };
        genreColumns = new DashboardChartControl(ChartKind.Bar, "Performers",
            ChartColorKey.Performer, "No genres yet.") { Name = "genreColumns" };
        categoryDonut = new DashboardChartControl(ChartKind.Doughnut, "Category links",
            ChartColorKey.Vendor, "No categories yet.", Theme.VendorCategoryPalette) { Name = "categoryDonut" };
        AddChart(crewCostCard, crewCostBars);
        AddChart(genreCard, genreColumns);
        AddChart(categoryCard, categoryDonut);

        //show loading placeholders immediately because the first
        //database read starts after the main window is shown
        SetLoading(true); //no dashboard figures are available at construction
        musicalNoteStream = typeof(DashboardView).Assembly.GetManifestResourceStream("Festify.Assets.musical-note.gif")
            ?? throw new InvalidOperationException("The dashboard musical note resource is missing.");
        musicalNoteImage = Image.FromStream(musicalNoteStream);
        //a zero loop count keeps the musical note playing
        //while the dashboard is open
        var loopCount = musicalNoteImage.GetPropertyItem(0x5101)!;
        loopCount.Value = [0, 0]; //the gif stores the repeat count in two bytes
        musicalNoteImage.SetPropertyItem(loopCount);
        musicalNote.Image = musicalNoteImage;
        Theme.EnableDoubleBuffering(this);
        //use the local time at window creation
        welcomeLabel.Text = DateTime.Now.Hour switch
        {
            >= 5 and < 12 => "Good morning",
            >= 12 and < 18 => "Good afternoon",
            _ => "Good evening"
        };
        //route the refresh click through the controller
        //so the view only renders the eventual result
        refreshButton.Click += (_, e) => RefreshRequested?.Invoke(this, e);
        BindRole(performerCount, addPerformerButton, "Performer");
        BindRole(crewCount, addCrewButton, "Crew");
        BindRole(vendorCount, addVendorButton, "Vendor");
    }

    private void ResizePage()
    {
        page.Height = Math.Max(700, ClientSize.Height - Padding.Vertical);
    }

    private static void StyleQuickAdd(Guna2Button button, string role)
    {
        Theme.Button(button);
        button.Animated = false;
        button.FillColor = Theme.Surface;
        button.BorderThickness = 2;
        button.BorderColor = button.ForeColor = Theme.RoleAccent(role);
        button.HoverState.FillColor = Theme.RoleTint(role);
        button.HoverState.ForeColor = Theme.RoleAccent(role);
    }

    private static void AddChart(Guna2Panel card, DashboardChartControl chart)
    {
        Theme.Card(card, shadow: false);
        chart.Dock = DockStyle.Fill;
        chart.Margin = Padding.Empty;
        card.Controls.Add(chart);
        // Dock the heading before the chart fills the remaining space.
        chart.BringToFront();
    }

    //each role has two shortcuts, one to its filtered
    //people list and one to a new record of that role
    private void BindRole(LinkLabel view, Guna2Button add, string role)
    {
        view.LinkClicked += (_, _) => ViewRoleRequested?.Invoke(role);
        add.Click += (_, _) => AddRoleRequested?.Invoke(role);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            //detach the image before releasing
            //the stream used by the animation
            if (musicalNote is not null) musicalNote.Image = null;
            musicalNoteImage?.Dispose();
            musicalNoteStream?.Dispose();
            musicalNoteImage = null;
            musicalNoteStream = null;
        }
        base.Dispose(disposing);
    }

    //one service result supplies the headline,
    //role totals and charts for this refresh
    public void ShowDashboard(DashboardSnapshot newSnapshot)
    {
        ArgumentNullException.ThrowIfNull(newSnapshot);
        currentSnapshot = newSnapshot; //also used to restore visibility after loading
        emptyDatabase.Text = "No records yet. Use + Add to get started.";
        totalPeople.Text = newSnapshot.TotalPeople.ToString("N0");
        performerCount.Text = $"{newSnapshot.Performers:N0} {(newSnapshot.Performers == 1 ? "performer" : "performers")}";
        crewCount.Text = $"{newSnapshot.Crew:N0} crew";
        vendorCount.Text = $"{newSnapshot.Vendors:N0} {(newSnapshot.Vendors == 1 ? "vendor" : "vendors")}";
        //a successful read with zero records gives the user
        //an add action instead of a list of empty role counts
        //a festival can have people from one role only, so zero
        //counts for the other two roles still appear alongside that
        //role
        roleCounts.Visible = newSnapshot.TotalPeople != 0;
        emptyDatabase.Visible = newSnapshot.TotalPeople == 0;
        //show one-time fees separately from weekly crew costs
        figures.Text = $"Performer fees {newSnapshot.TotalPerformerFees:N0}  ·  Crew est. ~{newSnapshot.WeeklyCrewCost:N0} / week  ·  {newSnapshot.DistinctCategoryCount:N0} categories";
        //a department with no assigned crew keeps its place in the
        //series so comparisons follow the configured department
        //order
        crewCostBars.SetData(newSnapshot.CrewCostByDepartment);
        //the service limits the visible genre names and supplies
        //the number beyond that limit for the chart caption
        string genreOverflow = newSnapshot.AdditionalGenreCount switch
        {
            0 => "",
            1 => "1 more genre",
            var count => $"{count} more genres"
        };
        genreColumns.SetData(newSnapshot.DisplayGenres, genreOverflow);
        //count category links in the chart caption since
        //a vendor can contribute to three different slices
        categoryDonut.SetData(newSnapshot.VendorCategories,
            newSnapshot.VendorCategoryLinks > 0 ? $"{newSnapshot.VendorCategoryLinks:N0} category links" : "");
    }

    public void SetLoading(bool loading)
    {
        //keep the placeholders and chart loading
        //states in step while a refresh is underway
        refreshButton.Enabled = !loading;
        totalPeopleSkeleton.Visible = loading;
        totalPeople.Visible = !loading;
        roleCountsSkeleton.Visible = loading;
        roleCounts.Visible = !loading && currentSnapshot?.TotalPeople > 0;
        emptyDatabase.Visible = !loading &&
            (currentSnapshot == null || currentSnapshot.TotalPeople == 0);
        figuresSkeleton.Visible = loading;
        figures.Visible = !loading;
        crewCostBars.SetLoading(loading);
        genreColumns.SetLoading(loading);
        categoryDonut.SetLoading(loading);
    }

    //a failed read and a successful read of an empty festival
    //both have no chart values, but only a successful empty
    //read should invite the user to add the first record
    public void ShowLoadFailure()
    {
        //clear the previous figures on failure so an old total
        //cannot be read as a result from the failed refresh
        currentSnapshot = null; //the previous totals no longer describe a successful read
        totalPeople.Text = "-";
        figures.Text = string.Empty;
        emptyDatabase.Text = "Unable to load records. Use Refresh to try again.";
        crewCostBars.SetData([]);
        genreColumns.SetData([]);
        categoryDonut.SetData([]);
    }

    public void ShowStatus(string message, bool error = false)
    {
        recordsStatus.Text = message;
        recordsStatus.ForeColor = error ? Theme.Danger : Theme.Muted;
    }

}
