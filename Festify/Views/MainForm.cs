using Guna.UI2.WinForms;

using System.Windows.Forms.Automation;

namespace Festify.Views
{
    //the main window hosts one page at a time and leaves
    //loading records and choosing pages to its controller
    public partial class MainForm : Form
    {
        //sidebar clicks become requests that the controller can
        //handle through the same route as dashboard shortcuts
        public event EventHandler? DashboardRequested;
        public event EventHandler? PeopleRequested;
        public event EventHandler? ReportsRequested;
        private readonly Label toast = new()
        {
            Name = "successToast",
            AutoSize = true,
            Visible = false,
            UseMnemonic = false,
            BackColor = Theme.Accent,
            ForeColor = Theme.Surface,
            Font = Theme.BodyBoldFont,
            Padding = new Padding(16, 10, 16, 10),
            AccessibleRole = AccessibleRole.Alert
        };
        private readonly System.Windows.Forms.Timer toastTimer;

        public MainForm()
        {
            InitializeComponent();
            header.Controls.Add(toast);
            toast.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            toastTimer = new System.Windows.Forms.Timer(components) { Interval = 3500 };
            toastTimer.Tick += (_, _) =>
            {
                toastTimer.Stop();
                toast.Hide();
            };
            foreach (Guna2Button button in new[] { DashboardButton, PeopleButton, ReportsButton })
            {
                Theme.Button(button);
                button.BorderThickness = 0;
                button.CheckedState.FillColor = Theme.Accent;
                button.CheckedState.ForeColor = Theme.Surface;
            }
            DashboardButton.Click += DashboardButton_Click;
            PeopleButton.Click += PeopleButton_Click;
            ReportsButton.Click += ReportsButton_Click;
            navigation.SizeChanged += (_, _) => ResizeNavigationItems();
            ResizeNavigationItems();
            //buffer the window to reduce flicker
            //when switching pages
            Theme.EnableDoubleBuffering(this);
            SetStyle(ControlStyles.OptimizedDoubleBuffer | ControlStyles.AllPaintingInWmPaint, true);
        }

        public void ShowToast(string message)
        {
            toastTimer.Stop();
            toast.Text = message;
            toast.Location = new Point(windowControls.Left - toast.PreferredWidth - 12,
                (header.Height - toast.PreferredHeight) / 2);
            toast.BringToFront();
            toast.Show();
            toast.AccessibilityObject.RaiseAutomationNotification(
                AutomationNotificationKind.ActionCompleted,
                AutomationNotificationProcessing.MostRecent, message);
            toastTimer.Start();
        }

        private void ResizeNavigationItems()
        {
            int width = Math.Max(0, navigation.ClientSize.Width - navigation.Padding.Horizontal);
            foreach (Control item in navigation.Controls)
                item.Width = width;
        }

        public void ShowView(UserControl view, string title)
        {
            //suspend layout while exchanging pages
            //so the user sees the final arrangement in one pass
            contentPanel.SuspendLayout();
            //removing the old page leaves
            //it available for the next visit
            contentPanel.Controls.Clear();
            view.Dock = DockStyle.Fill;
            //hosting the existing control preserves page state such
            //as the report table toggle when navigating away and
            //back
            contentPanel.Controls.Add(view);
            //update the heading and highlighted navigation
            //item together so they identify the same page
            headerTitle.Text = title; //the controller supplies the current page name
            DashboardButton.Checked = title == "Dashboard";
            PeopleButton.Checked = title == "People";
            ReportsButton.Checked = title == "Reports";
            contentPanel.ResumeLayout(true); //lay out the replacement page at its final size
        }

        private void DashboardButton_Click(object? sender, EventArgs e)
        {
            DashboardRequested?.Invoke(this, e);
        }

        private void PeopleButton_Click(object? sender, EventArgs e)
        {
            PeopleRequested?.Invoke(this, e);
        }

        private void ReportsButton_Click(object? sender, EventArgs e)
        {
            ReportsRequested?.Invoke(this, e);
        }
    }
}
