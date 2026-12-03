using Guna.UI2.WinForms;
#nullable enable

namespace Festify.Views;

partial class DashboardView
{
    private TableLayoutPanel page = null!;
    private TableLayoutPanel header = null!;
    private Label welcomeLabel = null!;
    private Guna2Button refreshButton = null!;
    private FlowLayoutPanel headline = null!;
    private Panel totalPeopleSkeleton = null!;
    private Label totalPeople = null!;
    private Label peopleCaption = null!;
    private Panel detailHost = null!;
    private FlowLayoutPanel roleCounts = null!;
    private Label performerMarker = null!;
    private LinkLabel performerCount = null!;
    private Label performerSeparator = null!;
    private Label crewMarker = null!;
    private LinkLabel crewCount = null!;
    private Label crewSeparator = null!;
    private Label vendorMarker = null!;
    private LinkLabel vendorCount = null!;
    private Label emptyDatabase = null!;
    private Panel roleCountsSkeleton = null!;
    private TableLayoutPanel quickAdd = null!;
    private Guna2Button addPerformerButton = null!;
    private Guna2Button addCrewButton = null!;
    private Guna2Button addVendorButton = null!;
    private Panel figuresHost = null!;
    private Label figures = null!;
    private Panel figuresSkeleton = null!;
    private TableLayoutPanel details = null!;
    private TableLayoutPanel costRow = null!;
    private Guna2Panel crewCostCard = null!;
    private Label crewCostHeading = null!;
    private Guna2Panel genreCard = null!;
    private Label genreHeading = null!;
    private Guna2Panel categoryCard = null!;
    private Label categoryHeading = null!;
    private PictureBox musicalNote = null!;
    private Label recordsStatus = null!;

    private void InitializeComponent()
    {
        page = new TableLayoutPanel();
        header = new TableLayoutPanel();
        welcomeLabel = new Label();
        refreshButton = new Guna2Button();
        headline = new FlowLayoutPanel();
        totalPeopleSkeleton = new Panel();
        totalPeople = new Label();
        peopleCaption = new Label();
        detailHost = new Panel();
        roleCounts = new FlowLayoutPanel();
        performerMarker = new Label();
        performerCount = new LinkLabel();
        performerSeparator = new Label();
        crewMarker = new Label();
        crewCount = new LinkLabel();
        crewSeparator = new Label();
        vendorMarker = new Label();
        vendorCount = new LinkLabel();
        emptyDatabase = new Label();
        roleCountsSkeleton = new Panel();
        quickAdd = new TableLayoutPanel();
        addPerformerButton = new Guna2Button();
        addCrewButton = new Guna2Button();
        addVendorButton = new Guna2Button();
        figuresHost = new Panel();
        figures = new Label();
        figuresSkeleton = new Panel();
        details = new TableLayoutPanel();
        costRow = new TableLayoutPanel();
        crewCostCard = new Guna2Panel();
        crewCostHeading = new Label();
        genreCard = new Guna2Panel();
        genreHeading = new Label();
        categoryCard = new Guna2Panel();
        categoryHeading = new Label();
        musicalNote = new PictureBox();
        recordsStatus = new Label();
        ((System.ComponentModel.ISupportInitialize)musicalNote).BeginInit();
        page.SuspendLayout();
        header.SuspendLayout();
        headline.SuspendLayout();
        detailHost.SuspendLayout();
        roleCounts.SuspendLayout();
        quickAdd.SuspendLayout();
        figuresHost.SuspendLayout();
        details.SuspendLayout();
        costRow.SuspendLayout();
        crewCostCard.SuspendLayout();
        genreCard.SuspendLayout();
        categoryCard.SuspendLayout();
        SuspendLayout();

        // page
        page.Name = "page";
        page.Dock = DockStyle.Top;
        page.Margin = new Padding(0);
        page.ColumnCount = 1;
        page.RowCount = 7;
        page.Height = 700;
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 64F));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 34F));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        page.Controls.Add(header, 0, 0);
        page.Controls.Add(headline, 0, 1);
        page.Controls.Add(detailHost, 0, 2);
        page.Controls.Add(quickAdd, 0, 3);
        page.Controls.Add(figuresHost, 0, 4);
        page.Controls.Add(details, 0, 5);
        page.Controls.Add(recordsStatus, 0, 6);

        // header
        header.Name = "header";
        header.Dock = DockStyle.Fill;
        header.Margin = new Padding(0);
        header.ColumnCount = 2;
        header.RowCount = 1;
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 94F));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        header.Controls.Add(welcomeLabel, 0, 0);
        header.Controls.Add(refreshButton, 1, 0);

        // welcomeLabel
        welcomeLabel.Name = "welcomeLabel";
        welcomeLabel.Text = "Welcome";
        welcomeLabel.Dock = DockStyle.Fill;
        welcomeLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        welcomeLabel.ForeColor = Color.FromArgb(37, 35, 52);
        welcomeLabel.TextAlign = ContentAlignment.MiddleLeft;
        welcomeLabel.AutoEllipsis = true;

        // refreshButton
        refreshButton.Name = "refreshButton";
        refreshButton.Text = "Refresh";
        refreshButton.Dock = DockStyle.Fill;
        refreshButton.Margin = new Padding(0, 5, 0, 5);

        // headline
        headline.Name = "headline";
        headline.Dock = DockStyle.Fill;
        headline.WrapContents = false;
        headline.Margin = new Padding(0);
        headline.Controls.Add(totalPeopleSkeleton);
        headline.Controls.Add(totalPeople);
        headline.Controls.Add(peopleCaption);

        // totalPeopleSkeleton
        totalPeopleSkeleton.Name = "totalPeopleSkeleton";
        totalPeopleSkeleton.Size = new Size(110, 36);
        totalPeopleSkeleton.Margin = new Padding(0, 6, 0, 6);
        totalPeopleSkeleton.BackColor = Color.FromArgb(233, 235, 240);
        totalPeopleSkeleton.Visible = false;

        // totalPeople
        totalPeople.Name = "totalPeople";
        totalPeople.Text = "0";
        totalPeople.AutoSize = true;
        totalPeople.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        totalPeople.ForeColor = Color.FromArgb(47, 74, 99);
        totalPeople.MinimumSize = new Size(0, 48);
        totalPeople.Margin = new Padding(0);

        // peopleCaption
        peopleCaption.Name = "peopleCaption";
        peopleCaption.Text = "people on site";
        peopleCaption.AutoSize = true;
        peopleCaption.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
        peopleCaption.ForeColor = Color.FromArgb(37, 35, 52);
        peopleCaption.MinimumSize = new Size(0, 48);
        peopleCaption.Margin = new Padding(0);

        // detailHost
        detailHost.Name = "detailHost";
        detailHost.Dock = DockStyle.Fill;
        detailHost.Margin = new Padding(0);
        detailHost.Controls.Add(roleCounts);
        detailHost.Controls.Add(emptyDatabase);
        detailHost.Controls.Add(roleCountsSkeleton);

        // roleCounts
        roleCounts.Name = "roleCounts";
        roleCounts.Dock = DockStyle.Fill;
        roleCounts.WrapContents = false;
        roleCounts.Controls.Add(performerMarker);
        roleCounts.Controls.Add(performerCount);
        roleCounts.Controls.Add(performerSeparator);
        roleCounts.Controls.Add(crewMarker);
        roleCounts.Controls.Add(crewCount);
        roleCounts.Controls.Add(crewSeparator);
        roleCounts.Controls.Add(vendorMarker);
        roleCounts.Controls.Add(vendorCount);

        // performerMarker
        performerMarker.Name = "performerMarker";
        performerMarker.Text = "●";
        performerMarker.AutoSize = true;
        performerMarker.ForeColor = Color.FromArgb(91, 46, 255);
        performerMarker.Margin = new Padding(0);

        // performerCount
        performerCount.Name = "performerCount";
        performerCount.Text = "0 performers";
        performerCount.AutoSize = true;
        performerCount.LinkColor = Color.FromArgb(37, 35, 52);
        performerCount.ActiveLinkColor = Color.FromArgb(91, 46, 255);
        performerCount.LinkBehavior = LinkBehavior.HoverUnderline;
        performerCount.Cursor = Cursors.Hand;
        performerCount.Margin = new Padding(0);

        // performerSeparator
        performerSeparator.Name = "performerSeparator";
        performerSeparator.Text = "·";
        performerSeparator.AutoSize = true;
        performerSeparator.ForeColor = Color.FromArgb(107, 114, 128);
        performerSeparator.Margin = new Padding(5, 0, 5, 0);

        // crewMarker
        crewMarker.Name = "crewMarker";
        crewMarker.Text = "●";
        crewMarker.AutoSize = true;
        crewMarker.ForeColor = Color.FromArgb(232, 132, 36);
        crewMarker.Margin = new Padding(0);

        // crewCount
        crewCount.Name = "crewCount";
        crewCount.Text = "0 crew";
        crewCount.AutoSize = true;
        crewCount.LinkColor = Color.FromArgb(37, 35, 52);
        crewCount.ActiveLinkColor = Color.FromArgb(232, 132, 36);
        crewCount.LinkBehavior = LinkBehavior.HoverUnderline;
        crewCount.Cursor = Cursors.Hand;
        crewCount.Margin = new Padding(0);

        // crewSeparator
        crewSeparator.Name = "crewSeparator";
        crewSeparator.Text = "·";
        crewSeparator.AutoSize = true;
        crewSeparator.ForeColor = Color.FromArgb(107, 114, 128);
        crewSeparator.Margin = new Padding(5, 0, 5, 0);

        // vendorMarker
        vendorMarker.Name = "vendorMarker";
        vendorMarker.Text = "●";
        vendorMarker.AutoSize = true;
        vendorMarker.ForeColor = Color.FromArgb(32, 154, 99);
        vendorMarker.Margin = new Padding(0);

        // vendorCount
        vendorCount.Name = "vendorCount";
        vendorCount.Text = "0 vendors";
        vendorCount.AutoSize = true;
        vendorCount.LinkColor = Color.FromArgb(37, 35, 52);
        vendorCount.ActiveLinkColor = Color.FromArgb(32, 154, 99);
        vendorCount.LinkBehavior = LinkBehavior.HoverUnderline;
        vendorCount.Cursor = Cursors.Hand;
        vendorCount.Margin = new Padding(0);

        // emptyDatabase
        emptyDatabase.Name = "emptyDatabase";
        emptyDatabase.Text = "No records yet. Use + Add to get started.";
        emptyDatabase.Dock = DockStyle.Fill;
        emptyDatabase.ForeColor = Color.FromArgb(107, 114, 128);
        emptyDatabase.Visible = false;

        // roleCountsSkeleton
        roleCountsSkeleton.Name = "roleCountsSkeleton";
        roleCountsSkeleton.Location = new Point(0, 6);
        roleCountsSkeleton.Size = new Size(370, 18);
        roleCountsSkeleton.BackColor = Color.FromArgb(233, 235, 240);
        roleCountsSkeleton.Visible = false;

        // quickAdd
        quickAdd.Name = "quickAdd";
        quickAdd.Dock = DockStyle.Fill;
        quickAdd.Margin = new Padding(0);
        quickAdd.ColumnCount = 3;
        quickAdd.RowCount = 1;
        quickAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333332F));
        quickAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333332F));
        quickAdd.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.333332F));
        quickAdd.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        quickAdd.Controls.Add(addPerformerButton, 0, 0);
        quickAdd.Controls.Add(addCrewButton, 1, 0);
        quickAdd.Controls.Add(addVendorButton, 2, 0);

        // addPerformerButton
        addPerformerButton.Name = "addPerformerButton";
        addPerformerButton.Text = "♪  + Add performer";
        addPerformerButton.Dock = DockStyle.Fill;
        addPerformerButton.Margin = new Padding(4);

        // addCrewButton
        addCrewButton.Name = "addCrewButton";
        addCrewButton.Text = "⚒  + Add crew";
        addCrewButton.Dock = DockStyle.Fill;
        addCrewButton.Margin = new Padding(4);

        // addVendorButton
        addVendorButton.Name = "addVendorButton";
        addVendorButton.Text = "⌂  + Add vendor";
        addVendorButton.Dock = DockStyle.Fill;
        addVendorButton.Margin = new Padding(4);

        // figuresHost
        figuresHost.Name = "figuresHost";
        figuresHost.Dock = DockStyle.Fill;
        figuresHost.Controls.Add(figures);
        figuresHost.Controls.Add(figuresSkeleton);

        // figures
        figures.Name = "figures";
        figures.Dock = DockStyle.Fill;
        figures.Font = new Font("Segoe UI", 9F);
        figures.ForeColor = Color.FromArgb(107, 114, 128);
        figures.TextAlign = ContentAlignment.MiddleLeft;

        // figuresSkeleton
        figuresSkeleton.Name = "figuresSkeleton";
        figuresSkeleton.Location = new Point(0, 9);
        figuresSkeleton.Size = new Size(500, 16);
        figuresSkeleton.BackColor = Color.FromArgb(233, 235, 240);
        figuresSkeleton.Visible = false;

        // details
        details.Name = "details";
        details.Dock = DockStyle.Fill;
        details.Margin = new Padding(0);
        details.ColumnCount = 2;
        details.RowCount = 2;
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55F));
        details.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45F));
        details.RowStyles.Add(new RowStyle(SizeType.Absolute, 210F));
        details.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        details.Controls.Add(costRow, 0, 0);
        details.SetColumnSpan(costRow, 2);
        details.Controls.Add(genreCard, 0, 1);
        details.Controls.Add(categoryCard, 1, 1);

        // costRow
        costRow.Name = "costRow";
        costRow.Dock = DockStyle.Fill;
        costRow.Margin = new Padding(0);
        costRow.ColumnCount = 2;
        costRow.RowCount = 1;
        costRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 75F));
        costRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        costRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        costRow.Controls.Add(crewCostCard, 0, 0);
        costRow.Controls.Add(musicalNote, 1, 0);

        // crewCostCard
        crewCostCard.Name = "crewCostCard";
        crewCostCard.Dock = DockStyle.Fill;
        crewCostCard.Margin = new Padding(0, 0, 8, 8);
        crewCostCard.Padding = new Padding(12, 4, 12, 4);
        crewCostCard.FillColor = Color.White;
        crewCostCard.Controls.Add(crewCostHeading);

        // crewCostHeading
        crewCostHeading.Name = "crewCostHeading";
        crewCostHeading.Text = "Est. crew cost per week";
        crewCostHeading.Dock = DockStyle.Top;
        crewCostHeading.Height = 28;
        crewCostHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        crewCostHeading.ForeColor = Color.FromArgb(37, 35, 52);
        crewCostHeading.BackColor = Color.White;
        crewCostHeading.TextAlign = ContentAlignment.MiddleLeft;

        // genreCard
        genreCard.Name = "genreCard";
        genreCard.Dock = DockStyle.Fill;
        genreCard.Margin = new Padding(0, 8, 8, 0);
        genreCard.Padding = new Padding(12, 4, 12, 4);
        genreCard.FillColor = Color.White;
        genreCard.Controls.Add(genreHeading);

        // genreHeading
        genreHeading.Name = "genreHeading";
        genreHeading.Text = "Performers by genre";
        genreHeading.Dock = DockStyle.Top;
        genreHeading.Height = 28;
        genreHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        genreHeading.ForeColor = Color.FromArgb(37, 35, 52);
        genreHeading.BackColor = Color.White;
        genreHeading.TextAlign = ContentAlignment.MiddleLeft;

        // categoryCard
        categoryCard.Name = "categoryCard";
        categoryCard.Dock = DockStyle.Fill;
        categoryCard.Margin = new Padding(8, 8, 0, 0);
        categoryCard.Padding = new Padding(12, 4, 12, 4);
        categoryCard.FillColor = Color.White;
        categoryCard.Controls.Add(categoryHeading);

        // categoryHeading
        categoryHeading.Name = "categoryHeading";
        categoryHeading.Text = "Vendors by category";
        categoryHeading.Dock = DockStyle.Top;
        categoryHeading.Height = 28;
        categoryHeading.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        categoryHeading.ForeColor = Color.FromArgb(37, 35, 52);
        categoryHeading.BackColor = Color.White;
        categoryHeading.TextAlign = ContentAlignment.MiddleLeft;

        // musicalNote
        musicalNote.Name = "musicalNote";
        musicalNote.Dock = DockStyle.Fill;
        musicalNote.Margin = new Padding(8, 0, 0, 8);
        musicalNote.SizeMode = PictureBoxSizeMode.Zoom;
        musicalNote.BackColor = Color.FromArgb(247, 247, 250);
        musicalNote.TabStop = false;

        // recordsStatus
        recordsStatus.Name = "recordsStatus";
        recordsStatus.Dock = DockStyle.Fill;
        recordsStatus.Font = new Font("Segoe UI", 9F);
        recordsStatus.ForeColor = Color.FromArgb(107, 114, 128);
        recordsStatus.TextAlign = ContentAlignment.MiddleLeft;
        recordsStatus.AutoEllipsis = true;

        AutoScaleMode = AutoScaleMode.Dpi;
        AutoScroll = true;
        BackColor = Color.FromArgb(247, 247, 250);
        Font = new Font("Segoe UI", 10F);
        Name = "DashboardView";
        Padding = new Padding(24, 12, 24, 10);
        Size = new Size(1066, 730);
        Controls.Add(page);
        ((System.ComponentModel.ISupportInitialize)musicalNote).EndInit();
        categoryCard.ResumeLayout(false);
        genreCard.ResumeLayout(false);
        crewCostCard.ResumeLayout(false);
        costRow.ResumeLayout(false);
        details.ResumeLayout(false);
        figuresHost.ResumeLayout(false);
        quickAdd.ResumeLayout(false);
        roleCounts.ResumeLayout(true);
        detailHost.ResumeLayout(false);
        headline.ResumeLayout(true);
        header.ResumeLayout(false);
        page.ResumeLayout(false);
        ResumeLayout(false);
    }
}
