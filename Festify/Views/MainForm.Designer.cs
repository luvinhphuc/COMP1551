using Guna.UI2.WinForms;
#nullable enable

namespace Festify.Views;

partial class MainForm
{
    private System.ComponentModel.IContainer components = null!;
    private Guna2BorderlessForm borderless = null!;
    private Guna2DragControl drag = null!;
    private Guna2Panel sidebar = null!;
    private FlowLayoutPanel navigation = null!;
    private Label brand = null!;
    private Panel navigationDivider = null!;
    private Guna2Button DashboardButton = null!;
    private Guna2Button PeopleButton = null!;
    private Guna2Button ReportsButton = null!;
    private Guna2Panel workspacePanel = null!;
    private Guna2Panel contentPanel = null!;
    private Guna2Panel header = null!;
    private Label headerTitle = null!;
    private Panel windowControls = null!;
    private Guna2ControlBox minimize = null!;
    private Guna2ControlBox maximize = null!;
    private Guna2ControlBox close = null!;

    protected override void Dispose(bool disposing)
    {
        if (disposing) components?.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        borderless = new Guna2BorderlessForm(components);
        drag = new Guna2DragControl(components);
        sidebar = new Guna2Panel();
        navigation = new FlowLayoutPanel();
        brand = new Label();
        navigationDivider = new Panel();
        DashboardButton = new Guna2Button();
        PeopleButton = new Guna2Button();
        ReportsButton = new Guna2Button();
        workspacePanel = new Guna2Panel();
        contentPanel = new Guna2Panel();
        header = new Guna2Panel();
        headerTitle = new Label();
        windowControls = new Panel();
        minimize = new Guna2ControlBox();
        maximize = new Guna2ControlBox();
        close = new Guna2ControlBox();
        sidebar.SuspendLayout();
        navigation.SuspendLayout();
        workspacePanel.SuspendLayout();
        header.SuspendLayout();
        windowControls.SuspendLayout();
        SuspendLayout();

        // sidebar
        sidebar.Name = "sidebar";
        sidebar.Dock = DockStyle.Left;
        sidebar.Width = 264;
        sidebar.FillColor = Color.White;
        sidebar.BorderColor = Color.FromArgb(229, 231, 235);
        sidebar.BorderThickness = 1;
        sidebar.Controls.Add(navigation);

        // navigation
        navigation.Name = "navigation";
        navigation.Dock = DockStyle.Fill;
        navigation.FlowDirection = FlowDirection.TopDown;
        navigation.WrapContents = false;
        navigation.Padding = new Padding(16, 20, 16, 0);
        navigation.BackColor = Color.White;
        navigation.Controls.Add(brand);
        navigation.Controls.Add(navigationDivider);
        navigation.Controls.Add(DashboardButton);
        navigation.Controls.Add(PeopleButton);
        navigation.Controls.Add(ReportsButton);

        // brand
        brand.Name = "brand";
        brand.Text = "festify";
        brand.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        brand.ForeColor = Color.FromArgb(47, 74, 99);
        brand.Size = new Size(232, 38);
        brand.Margin = new Padding(0);
        brand.Padding = new Padding(12, 0, 0, 0);
        brand.TextAlign = ContentAlignment.MiddleLeft;

        // The divider and its margins preserve the navigation buttons' vertical position.
        navigationDivider.Name = "navigationDivider";
        navigationDivider.Size = new Size(232, 1);
        navigationDivider.BackColor = Color.FromArgb(229, 231, 235);
        navigationDivider.Margin = new Padding(0, 48, 0, 22);

        // DashboardButton
        DashboardButton.Name = "DashboardButton";
        DashboardButton.Text = "Dashboard";
        DashboardButton.Size = new Size(232, 50);
        DashboardButton.Margin = new Padding(0, 0, 0, 8);
        DashboardButton.TextAlign = HorizontalAlignment.Left;

        // PeopleButton
        PeopleButton.Name = "PeopleButton";
        PeopleButton.Text = "People";
        PeopleButton.Size = new Size(232, 50);
        PeopleButton.Margin = new Padding(0, 0, 0, 8);
        PeopleButton.TextAlign = HorizontalAlignment.Left;

        // ReportsButton
        ReportsButton.Name = "ReportsButton";
        ReportsButton.Text = "Reports";
        ReportsButton.Size = new Size(232, 50);
        ReportsButton.Margin = new Padding(0, 0, 0, 8);
        ReportsButton.TextAlign = HorizontalAlignment.Left;

        // workspacePanel
        workspacePanel.Name = "workspacePanel";
        workspacePanel.Dock = DockStyle.Fill;
        workspacePanel.FillColor = Color.FromArgb(247, 247, 250);
        workspacePanel.Controls.Add(contentPanel);
        workspacePanel.Controls.Add(header);

        // contentPanel
        contentPanel.Name = "contentPanel";
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.FillColor = Color.FromArgb(247, 247, 250);

        // header
        header.Name = "header";
        header.Dock = DockStyle.Top;
        header.Height = 70;
        header.FillColor = Color.FromArgb(247, 247, 250);
        header.Padding = new Padding(24, 8, 24, 8);
        header.Controls.Add(headerTitle);
        header.Controls.Add(windowControls);

        // headerTitle
        headerTitle.Name = "headerTitle";
        headerTitle.Text = "Dashboard";
        headerTitle.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        headerTitle.ForeColor = Color.FromArgb(37, 35, 52);
        headerTitle.Dock = DockStyle.Fill;
        headerTitle.TextAlign = ContentAlignment.MiddleLeft;

        // windowControls
        windowControls.Name = "windowControls";
        windowControls.Dock = DockStyle.Right;
        windowControls.Width = 120;
        windowControls.BackColor = Color.FromArgb(247, 247, 250);
        windowControls.Controls.Add(minimize);
        windowControls.Controls.Add(maximize);
        windowControls.Controls.Add(close);

        // minimize
        minimize.Name = "minimize";
        minimize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MinimizeBox;
        minimize.Location = new Point(0, 8);
        minimize.Size = new Size(36, 36);
        minimize.FillColor = Color.FromArgb(247, 247, 250);
        minimize.IconColor = Color.FromArgb(37, 35, 52);

        // maximize
        maximize.Name = "maximize";
        maximize.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.MaximizeBox;
        maximize.Location = new Point(40, 8);
        maximize.Size = new Size(36, 36);
        maximize.FillColor = Color.FromArgb(247, 247, 250);
        maximize.IconColor = Color.FromArgb(37, 35, 52);

        // close
        close.Name = "close";
        close.ControlBoxType = Guna.UI2.WinForms.Enums.ControlBoxType.CloseBox;
        close.Location = new Point(80, 8);
        close.Size = new Size(36, 36);
        close.FillColor = Color.FromArgb(247, 247, 250);
        close.IconColor = Color.FromArgb(37, 35, 52);

        // MainForm
        Name = "MainForm";
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(247, 247, 250);
        ClientSize = new Size(1680, 1000);
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.None;
        MinimumSize = new Size(1100, 700);
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Festify";
        Controls.Add(workspacePanel);
        Controls.Add(sidebar);
        borderless.BorderRadius = 12;
        borderless.ResizeForm = true;
        borderless.ContainerControl = this;
        drag.TargetControl = header;
        windowControls.ResumeLayout(false);
        header.ResumeLayout(false);
        workspacePanel.ResumeLayout(false);
        navigation.ResumeLayout(false);
        sidebar.ResumeLayout(false);
        ResumeLayout(false);
    }
}
