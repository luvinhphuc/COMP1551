using Guna.UI2.WinForms;
using Guna.Charts.WinForms;
using System.Reflection;

namespace Festify.Views;

//shared presentation settings keep the same role, selection
//and action recognizable across the three pages
public static class Theme
{
    public static readonly Color Accent = ColorTranslator.FromHtml("#2F4A63");
    public static readonly Color AccentTint = ColorTranslator.FromHtml("#CFEAE0");
    public static readonly Color PerformerAccent = ColorTranslator.FromHtml("#5B2EFF");
    public static readonly Color CrewAccent = ColorTranslator.FromHtml("#E88424");
    //distinguish part-time observations in the pay scatter plot
    public static readonly Color CrewPartTime = ColorTranslator.FromHtml("#F3BD86");
    //the crew palette lets the budget chart distinguish departments
    //while keeping their slices in the crew color family
    public static IReadOnlyList<Color> CrewDepartmentPalette { get; } = Array.AsReadOnly(new[]
    {
        CrewAccent, ColorTranslator.FromHtml("#AC5510"), CrewPartTime,
        ColorTranslator.FromHtml("#CE701B"), ColorTranslator.FromHtml("#F8DCC0")
    });
    public static readonly Color VendorAccent = ColorTranslator.FromHtml("#209A63");
    //the five shades match the maximum number of slices
    public static IReadOnlyList<Color> VendorCategoryPalette { get; } = Array.AsReadOnly(new[]
    {
        ColorTranslator.FromHtml("#166443"), VendorAccent,
        ColorTranslator.FromHtml("#48B581"), ColorTranslator.FromHtml("#80CAA3"),
        ColorTranslator.FromHtml("#B5DFCA")
    });
    public static readonly Color Page = ColorTranslator.FromHtml("#F7F7FA");
    public static readonly Color Surface = Color.White;
    public static readonly Color Text = ColorTranslator.FromHtml("#252334");
    public static readonly Color Muted = ColorTranslator.FromHtml("#6B7280");
    public static readonly Color Border = ColorTranslator.FromHtml("#E5E7EB");
    public static readonly Color Zebra = ColorTranslator.FromHtml("#FAFAFC");
    //reserve red for errors and destructive actions
    public static readonly Color Danger = ColorTranslator.FromHtml("#D92D20");
    public static readonly Color ChartGrey = ColorTranslator.FromHtml("#A5A5B3");
    public static readonly Color ChartDark = ColorTranslator.FromHtml("#58586B");

    //reuse fonts across controls
    //for the lifetime of the application
    public static readonly Font TitleFont = new("Segoe UI", 18F, FontStyle.Bold);
    public static readonly Font BodyFont = new("Segoe UI", 10F);
    public static readonly Font BodyBoldFont = new("Segoe UI", 10F, FontStyle.Bold);
    public static readonly Font CaptionFont = new("Segoe UI", 9F);
    public static readonly Font CaptionBoldFont = new("Segoe UI", 9F, FontStyle.Bold);
    public static readonly Font HeroNumberFont = new("Segoe UI", 28F, FontStyle.Bold);

    public const int PagePadding = 24;
    public const int CardGap = 16;
    public const int CardRadius = 12;

    //use the same role color for navigation
    //links, buttons and row markers
    public static Color RoleAccent(string role) => role switch
    {
        "Performer" => PerformerAccent,
        "Crew" => CrewAccent,
        "Vendor" => VendorAccent,
        _ => Muted
    };

    //derive a pale background from the role color so the filter
    //button and quick-add button can share a hover state
    public static Color RoleTint(string role)
    {
        Color color = RoleAccent(role);
        return Color.FromArgb(230 + color.R / 10, 230 + color.G / 10, 230 + color.B / 10);
    }

    public static void EnableDoubleBuffering(Control control)
    {
        //enable buffering on controls
        //that do not expose it publicly
        typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)!
            .SetValue(control, true);
    }

    //cards can drop the shadow around large tables and charts
    //while keeping the same outline as metric cards
    public static void Card(Guna2Panel panel, bool shadow = true)
    {
        panel.FillColor = Surface;
        panel.BorderRadius = CardRadius;
        panel.BorderColor = Border;
        panel.BorderThickness = 1;
        panel.ShadowDecoration.Enabled = shadow;
        panel.ShadowDecoration.Depth = 4;
        panel.ShadowDecoration.Color = Border;
    }

    //the button kind distinguishes the primary save
    //action, secondary actions and destructive deletion
    public static void Button(Guna2Button button, ButtonKind kind = ButtonKind.Secondary)
    {
        button.BorderRadius = 10;
        button.Font = BodyBoldFont;
        button.Cursor = Cursors.Hand;
        button.BorderThickness = kind == ButtonKind.Secondary ? 1 : 0;
        button.BorderColor = kind == ButtonKind.Secondary ? Border : Color.Transparent;
        button.FillColor = kind switch
        {
            ButtonKind.Primary => Accent,
            ButtonKind.Danger => Danger, //destructive actions use the error color
            _ => Surface
        };
        button.ForeColor = kind == ButtonKind.Secondary ? Text : Surface;
        button.HoverState.FillColor = kind switch
        {
            ButtonKind.Danger => Danger,
            _ => AccentTint
        };
        //keep primary button text legible
        //against the lighter hover background
        button.HoverState.ForeColor = kind == ButtonKind.Danger ? Surface : Accent;
    }

    public static void Input(Guna2TextBox box)
    {
        box.Font = BodyFont;
        box.BorderRadius = 8;
        box.BorderColor = Border;
        box.FillColor = Surface;
        box.PlaceholderForeColor = Muted;
        box.FocusedState.BorderColor = Accent;
    }

    //fixed-choice controls are shared
    //by role lookups and the report selector
    public static void Combo(Guna2ComboBox box)
    {
        box.Font = BodyFont;
        box.BorderRadius = 8;
        box.BorderColor = Border;
        box.FillColor = Surface;
        box.ForeColor = Text;
        box.DropDownStyle = ComboBoxStyle.DropDownList;
    }

    public static void Grid(Guna2DataGridView grid)
    {
        EnableDoubleBuffering(grid);
        grid.AutoGenerateColumns = false;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        //records are edited through the person dialog so the table
        //allows selection and prevents edits in its cells
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.AllowUserToDeleteRows = false;
        grid.AllowUserToResizeRows = false;
        //edit and delete operate on one saved id,
        //so selecting a row replaces the previous selection
        grid.MultiSelect = false;
        grid.RowHeadersVisible = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.BackgroundColor = Surface;
        grid.BorderStyle = BorderStyle.None;
        grid.GridColor = Border;
        grid.EnableHeadersVisualStyles = false; //let the shared header colors take effect
        grid.ColumnHeadersHeight = 42;
        grid.RowTemplate.Height = 40;
        grid.ColumnHeadersDefaultCellStyle.BackColor = Page;
        grid.ColumnHeadersDefaultCellStyle.ForeColor = Text;
        grid.ColumnHeadersDefaultCellStyle.Font = BodyBoldFont;
        grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = Page;
        grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = Text;
        grid.DefaultCellStyle.BackColor = Surface;
        grid.DefaultCellStyle.ForeColor = Text;
        grid.DefaultCellStyle.Font = BodyFont;
        grid.DefaultCellStyle.SelectionBackColor = AccentTint;
        grid.DefaultCellStyle.SelectionForeColor = Text;
        grid.AlternatingRowsDefaultCellStyle.BackColor = Zebra;
        //configure the library's theme styles as well as the native
        //grid styles so both use the same selection colors
        grid.ThemeStyle.HeaderStyle.BackColor = Page;
        grid.ThemeStyle.HeaderStyle.ForeColor = Text;
        grid.ThemeStyle.HeaderStyle.Font = BodyBoldFont;
        grid.ThemeStyle.RowsStyle.BackColor = Surface;
        grid.ThemeStyle.RowsStyle.ForeColor = Text;
        grid.ThemeStyle.RowsStyle.Font = BodyFont;
        grid.ThemeStyle.RowsStyle.SelectionBackColor = AccentTint;
        grid.ThemeStyle.RowsStyle.SelectionForeColor = Text;
    }

    //center the chart within a host
    //that can grow beyond the maximum useful plot size
    public static Panel ChartHost(GunaChart chart, int maxWidth, int maxHeight)
    {
        var host = new Panel { Dock = DockStyle.Fill, BackColor = Surface };
        EnableDoubleBuffering(host);
        chart.Dock = DockStyle.None;
        chart.BackColor = Surface;
        chart.Animation.Duration = 0; //resizing the report host should not animate the plot
        host.Controls.Add(chart);
        host.Resize += (_, _) =>
        {
            //docking can briefly give the host no space
            //during layout, so wait for a usable size
            //before positioning the plot
            if (host.ClientSize.Width <= 0 || host.ClientSize.Height <= 0) return;
            int width = Math.Min(host.ClientSize.Width, maxWidth);
            int height = Math.Min(host.ClientSize.Height, maxHeight);
            //keep the chart at its capped size
            //when a large window grows
            var bounds = new Rectangle((host.ClientSize.Width - width) / 2,
                (host.ClientSize.Height - height) / 2, width, height);
            //avoid setting unchanged bounds because
            //that can trigger another layout and repaint
            if (chart.Bounds != bounds) chart.Bounds = bounds;
        };
        return host;
    }
}

public enum ButtonKind { Primary, Secondary, Danger }
