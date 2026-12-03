using Festify.Models;
using Guna.UI2.WinForms;

namespace Festify.Views;

//show a list of people alongside the details
//and actions for one selected record
public sealed class PeopleView : UserControl
{
    private readonly Guna2DataGridView dataGrid = new() { Dock = DockStyle.Fill };
    //share the search box so switching roles preserves the query
    private readonly Guna2TextBox searchBox = new() { Dock = DockStyle.Fill, PlaceholderText = "ID, name, email" };
    private readonly Guna2Button addButton = new() { Text = "+ Add ▾", Dock = DockStyle.Right, Width = 120 };
    private readonly Guna2Button exportButton = new() { Name = "exportPeople", Text = "Export CSV", Dock = DockStyle.Fill };
    private readonly Guna2Button editButton = new() { Text = "Edit", Width = 100, Height = 38 };
    private readonly Guna2Button deleteButton = new() { Text = "Delete", Width = 100, Height = 38 };
    private readonly ContextMenuStrip addMenu = new();
    //wait for a short pause in typing so a single search
    //phrase does not rebuild the grid on every keystroke
    private readonly System.Windows.Forms.Timer searchTimer = new() { Interval = 250 };
    private readonly Dictionary<string, Guna2Button> chips = new();
    private readonly FlowLayoutPanel detailFields = new() { Dock = DockStyle.Fill, AutoScroll = true,
        FlowDirection = FlowDirection.TopDown, WrapContents = false, BackColor = Theme.Surface };
    private readonly Label recordCount = TextLabel("0 records");
    private readonly Label footer = TextLabel("");
    private readonly Label status = TextLabel("");
    private readonly Label empty = TextLabel("No records yet. Use + Add to create one.");
    //rebuilding the grid can raise selection
    //and text events before the rows are ready
    private bool updating; //suppresses events raised by programmatic changes
    //track data availability separately from row selection
    //because a successful empty load still allows adding a person
    private bool available;
    private int totalCount; //festival headcount before applying search or role

    //clearing the selection can leave a current row behind
    private Person? SelectedPerson => dataGrid.SelectedRows.Count == 0 ? null : dataGrid.SelectedRows[0].Tag as Person;
    public int? SelectedPersonID => SelectedPerson?.PersonID;
    public string? SelectedRole => SelectedPerson?.Role;
    public string Role { get; private set; } = "All"; //initially include every role
    public string Query => searchBox.Text.Trim(); //search ignores whitespace around the term
    //the view reports what the user selected
    //while the controller owns the database operations
    public event Action<string>? AddRequested;
    public event EventHandler? EditRequested;
    public event EventHandler? DeleteRequested;
    public event EventHandler? ExportRequested;
    public event Action<string, string>? FilterRequested;

    public PeopleView()
    {
        Name = "PeopleView";
        BackColor = Theme.Page;
        Font = Theme.BodyFont;
        Padding = new Padding(Theme.PagePadding, 12, Theme.PagePadding, 10);
        AutoScaleMode = AutoScaleMode.Dpi;
        Theme.EnableDoubleBuffering(this);
        Theme.Grid(dataGrid);
        Theme.Input(searchBox);
        Theme.Button(addButton, ButtonKind.Primary);
        Theme.Button(exportButton);
        exportButton.Click += (_, e) => ExportRequested?.Invoke(this, e);
        Theme.Button(editButton);
        Theme.Button(deleteButton, ButtonKind.Danger);
        //attach handlers after setup
        //so initial values do not request a filter
        BuildLayout();

        searchBox.AccessibleName = "Search people by ID, name or email";
        //restart the delay on each text change and send
        //the current role together with the final search term
        searchBox.TextChanged += (_, _) => { if (!updating) { searchTimer.Stop(); searchTimer.Start(); } };
        searchTimer.Tick += (_, _) => { searchTimer.Stop(); FilterRequested?.Invoke(Role, Query); };
        dataGrid.SelectionChanged += (_, _) => { if (!updating) RenderDetails(); };
        //draw the role marker separately
        //so copying a cell returns plain text
        dataGrid.CellPainting += PaintRoleDot;
        editButton.Click += (_, e) => EditRequested?.Invoke(this, e);
        deleteButton.Click += (_, e) => DeleteRequested?.Invoke(this, e);
        //in the all-roles list the add menu must ask
        //which subtype to create
        //in an individual role list the active
        //filter already answers that question
        foreach (string role in new[] { "Performer", "Crew", "Vendor" })
            addMenu.Items.Add(role, null, (_, _) => AddRequested?.Invoke(role));
        addButton.Click += (_, _) =>
        {
            //the mixed list has no default role to create
            if (Role == "All") addMenu.Show(addButton, new Point(0, addButton.Height));
            else AddRequested?.Invoke(Role);
        };
        //start with actions disabled until the controller
        //reports that the first read succeeded
        SetState(false, "Data not loaded. Use Refresh on the Dashboard.");
        RenderDetails();
    }

    //keep detail actions in reach
    //while the fields above them scroll
    private void BuildLayout()
    {
        var page = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, RowCount = 6 };
        page.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        foreach (float height in new[] { 50F, 48F, 48F }) page.RowStyles.Add(new RowStyle(SizeType.Absolute, height));
        page.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 26));
        page.RowStyles.Add(new RowStyle(SizeType.Absolute, 24));
        var header = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, RowCount = 1 };
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 136));
        header.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 128));
        header.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        recordCount.Dock = DockStyle.Fill;
        addButton.Dock = DockStyle.Fill;
        addButton.Margin = exportButton.Margin = new Padding(4, 2, 4, 6);
        header.Controls.Add(recordCount, 0, 0);
        header.Controls.Add(exportButton, 1, 0);
        header.Controls.Add(addButton, 2, 0);
        page.Controls.Add(header, 0, 0);

        //filter buttons share the available width
        //so all roles remain reachable when the window is resized
        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 5, RowCount = 1 };
        filters.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 105));
        filters.Controls.Add(TextLabel("View by role:"), 0, 0);
        int column = 1;
        foreach (string role in new[] { "All", "Performer", "Crew", "Vendor" })
        {
            filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25));
            var chip = new Guna2Button { Dock = DockStyle.Fill, Tag = role, Margin = new Padding(3, 4, 3, 4) };
            Theme.Button(chip);
            chip.Font = Theme.CaptionBoldFont;
            chip.ForeColor = Theme.RoleAccent(role);
            chip.CheckedState.FillColor = Theme.RoleTint(role);
            chip.CheckedState.ForeColor = Theme.RoleAccent(role);
            //carry the current search into the newly selected role
            //so both constraints continue to apply
            chip.Click += (_, _) => SetFilter(role, Query); //the search term survives role changes
            chips.Add(role, chip);
            filters.Controls.Add(chip, column++, 0);
        }
        page.Controls.Add(filters, 0, 1);
        searchBox.Margin = new Padding(3, 4, 3, 6);
        page.Controls.Add(searchBox, 0, 2);

        //let wide role tables scroll horizontally
        //so their columns stay readable
        var body = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        body.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        body.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 280));
        body.SizeChanged += (_, _) =>
        {
            body.ColumnStyles[1].Width = Math.Clamp(body.ClientSize.Width * 0.26F, 280, 360);
        };
        //reserve one region for either the grid or its empty
        //message so the detail card does not shift
        var gridHost = new Panel { Dock = DockStyle.Fill, BackColor = Theme.Surface };
        empty.Dock = DockStyle.Fill;
        empty.TextAlign = ContentAlignment.MiddleCenter;
        gridHost.Controls.Add(dataGrid);
        gridHost.Controls.Add(empty);
        body.Controls.Add(gridHost, 0, 0);
        var card = new Guna2Panel { Dock = DockStyle.Fill, Padding = new Padding(12), Margin = new Padding(8, 0, 0, 0) };
        Theme.Card(card, shadow: false);
        var actions = new TableLayoutPanel { Dock = DockStyle.Bottom, Height = 46, BackColor = Theme.Surface,
            ColumnCount = 2, RowCount = 1 };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        editButton.Dock = deleteButton.Dock = DockStyle.Fill;
        editButton.Margin = new Padding(0, 4, 4, 4);
        deleteButton.Margin = new Padding(4, 4, 0, 4);
        actions.Controls.Add(editButton, 0, 0);
        actions.Controls.Add(deleteButton, 1, 0);
        //update the width of existing detail labels after resizing
        //so long emails and category names still wrap
        detailFields.SizeChanged += (_, _) => ResizeDetails();
        card.Controls.Add(detailFields);
        card.Controls.Add(actions);
        body.Controls.Add(card, 1, 0);
        page.Controls.Add(body, 0, 3);
        page.Controls.Add(footer, 0, 4);
        page.Controls.Add(status, 0, 5);
        Controls.Add(page);
    }

    //apply the role and query together
    //when navigating from another page
    public void SetFilter(string role, string query)
    {
        if (!chips.ContainsKey(role)) throw new ArgumentOutOfRangeException(nameof(role));
        //cancel pending text input before applying a programmatic
        //filter and send a single request once both values are set
        searchTimer.Stop();
        updating = true;
        try { Role = role; searchBox.Text = query; }
        finally { updating = false; }
        FilterRequested?.Invoke(Role, Query);
    }

    public void ShowPeople(IReadOnlyList<Person> filtered, IReadOnlyList<Person> people)
    {
        //save the selected id before replacing the rows on refresh
        int? selected = SelectedPersonID;
        //calculate the role counts from the full list so a search
        //changes the visible rows without changing the role totals
        totalCount = people.Count;
        //for example, searching for one matching crew member
        //changes the grid to one row while the crew filter still
        //shows the size of the whole crew
        var totals = people.ToLookup(p => p.Role);
        foreach (var (role, chip) in chips)
        {
            string caption = role is "Performer" or "Vendor" ? role + "s" : role;
            chip.Text = $"{(role == "All" ? "" : "● ")}{caption} {(role == "All" ? totalCount : totals[role].Count()):N0}";
            chip.Checked = role == Role; //one active role even if it currently has no matches
        }
        recordCount.Text = $"{totalCount:N0} {(totalCount == 1 ? "record" : "records")}";
        addButton.Text = Role == "All" ? "+ Add ▾" : "+ Add";
        //read this as matching records out of all loaded records,
        //including records hidden by another role
        footer.Text = $"Showing {filtered.Count:N0} of {totalCount:N0} records";
        //distinguish an empty database
        //from an empty role or search result
        empty.Text = totalCount == 0 ? "No records yet. Use + Add to create one." :
            Query.Length > 0 ? $"No matches for '{Query}'." : "No records for this role. Use + Add to create one.";
        empty.Visible = filtered.Count == 0;
        dataGrid.Visible = filtered.Count != 0;

        //suspend rendering while replacing both
        //the column definitions and row objects
        //selection events during this step
        //refer to a partially rebuilt table
        updating = true;
        dataGrid.SuspendLayout();
        try
        {
            dataGrid.Rows.Clear(); //discard references to previously loaded people
            dataGrid.Columns.Clear();
            //choose columns for the active role so crew wages
            //and vendor categories each have a suitable table
            var columns = PeopleTable.Columns(Role);
            foreach (var definition in columns)
            {
                string heading = definition.Heading;
                var column = new DataGridViewTextBoxColumn { HeaderText = heading, Name = heading,
                    MinimumWidth = heading switch { "ID" => 45, "Department" => 125, "Weekly cost" => 140,
                        "Name" or "Contact" => 150, "Email" => 170, _ => 100 },
                    FillWeight = heading == "ID" ? 40 : heading is "Name" or "Contact" or "Email" ? 160 : 100,
                    SortMode = DataGridViewColumnSortMode.NotSortable };
                //align amounts on the right so fees and weekly
                //costs are easier to compare down a column
                if (heading is "Fee" or "Rate/h" or "Weekly cost")
                    column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                //leave room for the role marker
                if (heading is "Name" or "Contact") column.DefaultCellStyle.Padding = new Padding(18, 0, 0, 0);
                dataGrid.Columns.Add(column);
            }
            //add the prepared rows in one batch
            //to avoid repeated layout passes
            var rows = filtered.Select(person =>
            {
                //keep the original person on the row so edits use
                //its id even if two contact names are identical
                var row = new DataGridViewRow { Tag = person, Height = dataGrid.RowTemplate.Height };
                row.CreateCells(dataGrid, columns.Select(c => (object)c.Text(person)).ToArray());
                return row;
            }).ToArray();
            if (rows.Length > 0) dataGrid.Rows.AddRange(rows);
            //clear the automatic first selection
            //before restoring the user's choice
            dataGrid.CurrentCell = null; //release the grid's implicit focus target
            dataGrid.ClearSelection();
            //restore by database id after rows are replaced
            //if an edit changes a person's name so it no longer
            //matches the search, restoring by id leaves the
            //selection empty and disables edit and delete
            if (selected.HasValue) SelectPerson(selected.Value);
        }
        finally { dataGrid.ResumeLayout(true); updating = false; }
        //rebuild the details once
        //after the final selection has been restored
        RenderDetails();
    }

    public void SelectPerson(int personID)
    {
        //a refreshed list contains new person objects, so object
        //reference equality cannot identify the selection from
        //before the refresh
        var row = dataGrid.Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.Tag as Person)?.PersonID == personID);
        //leave the selection empty if
        //the previous person is no longer visible
        if (row == null) return;
        dataGrid.CurrentCell = row.Cells[0];
        row.Selected = true;
        if (!updating) RenderDetails();
    }

    private void PaintRoleDot(object? sender, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex != 1) return; //skip the header and non-name columns
        //paint the standard text and selection background
        //before drawing the role color in the reserved margin
        e.Paint(e.ClipBounds, e.PaintParts);
        var person = (Person)dataGrid.Rows[e.RowIndex].Tag!;
        using var brush = new SolidBrush(Theme.RoleAccent(person.Role));
        e.Graphics!.FillEllipse(brush, e.CellBounds.X + 6, e.CellBounds.Y + e.CellBounds.Height / 2 - 4, 8, 8);
        e.Handled = true; //the cell and its marker have both been painted
    }

    private void RenderDetails()
    {
        detailFields.SuspendLayout();
        try
        {
            //release old labels when replacing the detail fields
            foreach (Control old in detailFields.Controls.Cast<Control>().ToArray()) old.Dispose();
            Person? person = SelectedPerson;
            //the list can contain records with no current
            //selection, so this prompt is separate from the empty
            //database message
            if (person == null) AddDetail("Select a person to see details.", Theme.Muted);
            else
            {
                AddDetail($"● {person.FullName}", Theme.RoleAccent(person.Role), true);
                AddDetail($"{person.Role} · #{person.PersonID}", Theme.Muted);
                //derive the detail groups from the same
                //role definitions as the grid
                //so both show consistent values
                //the detail panel follows the role of the selected
                //person
                foreach (var group in PeopleTable.Details(person).GroupBy(field => field.Group))
                {
                    AddDetail(group.Key, Theme.Muted, true);
                    foreach (var field in group) AddDetail($"{field.Label}\n{field.Value}", Theme.Text);
                }
            }
            UpdateButtons();
        }
        finally { detailFields.ResumeLayout(true); }
    }

    private void AddDetail(string text, Color color, bool bold = false)
    {
        detailFields.Controls.Add(new Label { Text = text, ForeColor = color, AutoSize = true,
            MaximumSize = new Size(DetailWidth, 0), Font = bold ? Theme.BodyBoldFont : Theme.CaptionFont,
            Margin = new Padding(0, 0, 0, 12) });
    }

    //reserve space for a scrollbar so revealing more
    //fields does not clip the right edge of wrapped text
    //allow labels to wrap within the scrollable area
    private int DetailWidth => Math.Max(1, detailFields.ClientSize.Width - SystemInformation.VerticalScrollBarWidth);

    private void ResizeDetails()
    {
        foreach (Control field in detailFields.Controls)
            field.MaximumSize = new Size(DetailWidth, 0);
    }

    public void SetState(bool isAvailable, string message)
    {
        available = isAvailable;
        status.Text = message;
        UpdateButtons();
    }

    private void UpdateButtons()
    {
        addButton.Enabled = available;
        exportButton.Enabled = available;
        searchBox.Enabled = available;
        //editing and deletion require a successful load
        //and a selected person
        editButton.Enabled = deleteButton.Enabled = available && SelectedPersonID.HasValue;
    }

    public string? ChooseCsvPath()
    {
        //stop the delayed search because the controller has
        //already chosen the filtered rows for this export
        searchTimer.Stop();
        using var dialog = new SaveFileDialog { Filter = "CSV files (*.csv)|*.csv", DefaultExt = "csv",
            AddExtension = true, FileName = $"festify-people-{Role.ToLowerInvariant()}.csv" };
        return dialog.ShowDialog(FindForm()) == DialogResult.OK ? dialog.FileName : null;
    }

    private static Label TextLabel(string text) => new() { Text = text, Dock = DockStyle.Fill,
        Font = Theme.CaptionFont, ForeColor = Theme.Muted, TextAlign = ContentAlignment.MiddleLeft };

    protected override void Dispose(bool disposing)
    {
        //release the timers and detached menus when the view closes
        if (disposing) { searchTimer.Dispose(); addMenu.Dispose(); }
        base.Dispose(disposing);
    }
}
