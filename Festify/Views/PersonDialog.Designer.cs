using Guna.UI2.WinForms;
#nullable enable

namespace Festify.Views;

partial class PersonDialog
{
    private Label titleLabel = null!;
    private Panel contentPanel = null!;
    private Panel cardGap = null!;
    private Guna2Panel contact = null!;
    private Label contactHeading = null!;
    private Label fullNameLabel = null!;
    private Guna2TextBox fullNameBox = null!;
    private Label phoneLabel = null!;
    private Guna2TextBox phoneBox = null!;
    private Label emailLabel = null!;
    private Guna2TextBox emailBox = null!;
    private Guna2Panel performerPanel = null!;
    private Label performerHeading = null!;
    private Label feeLabel = null!;
    private Guna2TextBox feeBox = null!;
    private Label genre1Label = null!;
    private Guna2ComboBox genre1Box = null!;
    private Label genre2Label = null!;
    private Guna2ComboBox genre2Box = null!;
    private Guna2Panel crewPanel = null!;
    private Label crewHeading = null!;
    private Label departmentLabel = null!;
    private Guna2ComboBox departmentBox = null!;
    private Label hourlyRateLabel = null!;
    private Guna2TextBox hourlyRateBox = null!;
    private Label employmentLabel = null!;
    private Guna2ComboBox employmentBox = null!;
    private Label weeklyHoursLabel = null!;
    private Guna2TextBox weeklyHoursBox = null!;
    private Guna2Panel vendorPanel = null!;
    private Label vendorHeading = null!;
    private Label vendorNameLabel = null!;
    private Guna2TextBox vendorNameBox = null!;
    private Label category1Label = null!;
    private Guna2ComboBox category1Box = null!;
    private Label category2Label = null!;
    private Guna2ComboBox category2Box = null!;
    private Label category3Label = null!;
    private Guna2ComboBox category3Box = null!;
    private Panel footer = null!;
    private Label errorLabel = null!;
    private Guna2Button saveButton = null!;
    private Guna2Button cancelButton = null!;

    private void InitializeComponent()
    {
        titleLabel = new Label();
        contentPanel = new Panel();
        cardGap = new Panel();
        contact = new Guna2Panel();
        contactHeading = new Label();
        fullNameLabel = new Label();
        fullNameBox = new Guna2TextBox();
        phoneLabel = new Label();
        phoneBox = new Guna2TextBox();
        emailLabel = new Label();
        emailBox = new Guna2TextBox();
        performerPanel = new Guna2Panel();
        performerHeading = new Label();
        feeLabel = new Label();
        feeBox = new Guna2TextBox();
        genre1Label = new Label();
        genre1Box = new Guna2ComboBox();
        genre2Label = new Label();
        genre2Box = new Guna2ComboBox();
        crewPanel = new Guna2Panel();
        crewHeading = new Label();
        departmentLabel = new Label();
        departmentBox = new Guna2ComboBox();
        hourlyRateLabel = new Label();
        hourlyRateBox = new Guna2TextBox();
        employmentLabel = new Label();
        employmentBox = new Guna2ComboBox();
        weeklyHoursLabel = new Label();
        weeklyHoursBox = new Guna2TextBox();
        vendorPanel = new Guna2Panel();
        vendorHeading = new Label();
        vendorNameLabel = new Label();
        vendorNameBox = new Guna2TextBox();
        category1Label = new Label();
        category1Box = new Guna2ComboBox();
        category2Label = new Label();
        category2Box = new Guna2ComboBox();
        category3Label = new Label();
        category3Box = new Guna2ComboBox();
        footer = new Panel();
        errorLabel = new Label();
        saveButton = new Guna2Button();
        cancelButton = new Guna2Button();
        contentPanel.SuspendLayout();
        contact.SuspendLayout();
        performerPanel.SuspendLayout();
        crewPanel.SuspendLayout();
        vendorPanel.SuspendLayout();
        footer.SuspendLayout();
        SuspendLayout();

        // titleLabel
        titleLabel.Name = "titleLabel";
        titleLabel.Dock = DockStyle.Top;
        titleLabel.Height = 50;
        titleLabel.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        titleLabel.ForeColor = Color.FromArgb(37, 35, 52);
        titleLabel.Text = "Add performer";

        // contentPanel
        contentPanel.Name = "contentPanel";
        contentPanel.Dock = DockStyle.Fill;
        contentPanel.AutoScroll = true;
        contentPanel.BackColor = Color.FromArgb(247, 247, 250);
        contentPanel.Controls.Add(vendorPanel);
        contentPanel.Controls.Add(crewPanel);
        contentPanel.Controls.Add(performerPanel);
        contentPanel.Controls.Add(cardGap);
        contentPanel.Controls.Add(contact);

        // cardGap
        cardGap.Name = "cardGap";
        cardGap.Dock = DockStyle.Top;
        cardGap.Height = 16;
        cardGap.BackColor = Color.FromArgb(247, 247, 250);

        // contact
        contact.Name = "contact";
        contact.Dock = DockStyle.Top;
        contact.Height = 232;
        contact.Padding = new Padding(16);
        contact.FillColor = Color.White;
        contact.Margin = new Padding(0, 0, 0, 16);
        contact.Controls.Add(contactHeading);
        contact.Controls.Add(fullNameLabel);
        contact.Controls.Add(fullNameBox);
        contact.Controls.Add(phoneLabel);
        contact.Controls.Add(phoneBox);
        contact.Controls.Add(emailLabel);
        contact.Controls.Add(emailBox);

        // contactHeading
        contactHeading.Name = "contactHeading";
        contactHeading.Text = "CONTACT";
        contactHeading.Location = new Point(16, 10);
        contactHeading.Size = new Size(484, 25);
        contactHeading.Font = new Font("Segoe UI", 9F);
        contactHeading.ForeColor = Color.FromArgb(107, 114, 128);

        // fullNameLabel
        fullNameLabel.Name = "fullNameLabel";
        fullNameLabel.Text = "Full name";
        fullNameLabel.Location = new Point(16, 35);
        fullNameLabel.Size = new Size(484, 22);
        fullNameLabel.Font = new Font("Segoe UI", 9F);
        fullNameLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // fullNameBox
        fullNameBox.Name = "fullNameBox";
        fullNameBox.AccessibleName = "Full name";
        fullNameBox.Location = new Point(16, 57);
        fullNameBox.Size = new Size(484, 38);

        // phoneLabel
        phoneLabel.Name = "phoneLabel";
        phoneLabel.Text = "Phone";
        phoneLabel.Location = new Point(16, 98);
        phoneLabel.Size = new Size(220, 22);
        phoneLabel.Font = new Font("Segoe UI", 9F);
        phoneLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // phoneBox
        phoneBox.Name = "phoneBox";
        phoneBox.AccessibleName = "Phone";
        phoneBox.Location = new Point(16, 120);
        phoneBox.Size = new Size(220, 38);

        // emailLabel
        emailLabel.Name = "emailLabel";
        emailLabel.Text = "Email";
        emailLabel.Location = new Point(16, 161);
        emailLabel.Size = new Size(484, 22);
        emailLabel.Font = new Font("Segoe UI", 9F);
        emailLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // emailBox
        emailBox.Name = "emailBox";
        emailBox.AccessibleName = "Email";
        emailBox.Location = new Point(16, 183);
        emailBox.Size = new Size(484, 38);

        // performerPanel
        performerPanel.Name = "performerPanel";
        performerPanel.Dock = DockStyle.Top;
        performerPanel.Height = 176;
        performerPanel.Padding = new Padding(16);
        performerPanel.FillColor = Color.White;
        performerPanel.Controls.Add(performerHeading);
        performerPanel.Controls.Add(feeLabel);
        performerPanel.Controls.Add(feeBox);
        performerPanel.Controls.Add(genre1Label);
        performerPanel.Controls.Add(genre1Box);
        performerPanel.Controls.Add(genre2Label);
        performerPanel.Controls.Add(genre2Box);

        // performerHeading
        performerHeading.Name = "performerHeading";
        performerHeading.Text = "ROLE DETAILS";
        performerHeading.Location = new Point(16, 10);
        performerHeading.Size = new Size(484, 25);
        performerHeading.Font = new Font("Segoe UI", 9F);
        performerHeading.ForeColor = Color.FromArgb(107, 114, 128);

        // feeLabel
        feeLabel.Name = "feeLabel";
        feeLabel.Text = "Fee";
        feeLabel.Location = new Point(16, 37);
        feeLabel.Size = new Size(220, 22);
        feeLabel.Font = new Font("Segoe UI", 9F);
        feeLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // feeBox
        feeBox.Name = "feeBox";
        feeBox.AccessibleName = "Fee";
        feeBox.Location = new Point(16, 59);
        feeBox.Size = new Size(220, 38);

        // genre1Label
        genre1Label.Name = "genre1Label";
        genre1Label.Text = "Genre 1";
        genre1Label.Location = new Point(16, 102);
        genre1Label.Size = new Size(220, 22);
        genre1Label.Font = new Font("Segoe UI", 9F);
        genre1Label.ForeColor = Color.FromArgb(37, 35, 52);

        // genre1Box
        genre1Box.Name = "genre1Box";
        genre1Box.AccessibleName = "Genre 1";
        genre1Box.Location = new Point(16, 124);
        genre1Box.Size = new Size(220, 38);

        // genre2Label
        genre2Label.Name = "genre2Label";
        genre2Label.Text = "Genre 2";
        genre2Label.Location = new Point(264, 102);
        genre2Label.Size = new Size(220, 22);
        genre2Label.Font = new Font("Segoe UI", 9F);
        genre2Label.ForeColor = Color.FromArgb(37, 35, 52);

        // genre2Box
        genre2Box.Name = "genre2Box";
        genre2Box.AccessibleName = "Genre 2";
        genre2Box.Location = new Point(264, 124);
        genre2Box.Size = new Size(220, 38);

        // crewPanel
        crewPanel.Name = "crewPanel";
        crewPanel.Dock = DockStyle.Top;
        crewPanel.Height = 176;
        crewPanel.Padding = new Padding(16);
        crewPanel.FillColor = Color.White;
        crewPanel.Visible = false;
        crewPanel.Controls.Add(crewHeading);
        crewPanel.Controls.Add(departmentLabel);
        crewPanel.Controls.Add(departmentBox);
        crewPanel.Controls.Add(hourlyRateLabel);
        crewPanel.Controls.Add(hourlyRateBox);
        crewPanel.Controls.Add(employmentLabel);
        crewPanel.Controls.Add(employmentBox);
        crewPanel.Controls.Add(weeklyHoursLabel);
        crewPanel.Controls.Add(weeklyHoursBox);

        // crewHeading
        crewHeading.Name = "crewHeading";
        crewHeading.Text = "ROLE DETAILS";
        crewHeading.Location = new Point(16, 10);
        crewHeading.Size = new Size(484, 25);
        crewHeading.Font = new Font("Segoe UI", 9F);
        crewHeading.ForeColor = Color.FromArgb(107, 114, 128);

        // departmentLabel
        departmentLabel.Name = "departmentLabel";
        departmentLabel.Text = "Department";
        departmentLabel.Location = new Point(16, 37);
        departmentLabel.Size = new Size(220, 22);
        departmentLabel.Font = new Font("Segoe UI", 9F);
        departmentLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // departmentBox
        departmentBox.Name = "departmentBox";
        departmentBox.AccessibleName = "Department";
        departmentBox.Location = new Point(16, 59);
        departmentBox.Size = new Size(220, 38);

        // hourlyRateLabel
        hourlyRateLabel.Name = "hourlyRateLabel";
        hourlyRateLabel.Text = "Rate/h";
        hourlyRateLabel.Location = new Point(264, 37);
        hourlyRateLabel.Size = new Size(220, 22);
        hourlyRateLabel.Font = new Font("Segoe UI", 9F);
        hourlyRateLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // hourlyRateBox
        hourlyRateBox.Name = "hourlyRateBox";
        hourlyRateBox.AccessibleName = "Rate/h";
        hourlyRateBox.Location = new Point(264, 59);
        hourlyRateBox.Size = new Size(220, 38);

        // employmentLabel
        employmentLabel.Name = "employmentLabel";
        employmentLabel.Text = "Type";
        employmentLabel.Location = new Point(16, 102);
        employmentLabel.Size = new Size(220, 22);
        employmentLabel.Font = new Font("Segoe UI", 9F);
        employmentLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // employmentBox
        employmentBox.Name = "employmentBox";
        employmentBox.AccessibleName = "Type";
        employmentBox.Location = new Point(16, 124);
        employmentBox.Size = new Size(220, 38);

        // weeklyHoursLabel
        weeklyHoursLabel.Name = "weeklyHoursLabel";
        weeklyHoursLabel.Text = "Weekly hours";
        weeklyHoursLabel.Location = new Point(264, 102);
        weeklyHoursLabel.Size = new Size(220, 22);
        weeklyHoursLabel.Font = new Font("Segoe UI", 9F);
        weeklyHoursLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // weeklyHoursBox
        weeklyHoursBox.Name = "weeklyHoursBox";
        weeklyHoursBox.AccessibleName = "Weekly hours";
        weeklyHoursBox.Location = new Point(264, 124);
        weeklyHoursBox.Size = new Size(220, 38);

        // vendorPanel
        vendorPanel.Name = "vendorPanel";
        vendorPanel.Dock = DockStyle.Top;
        vendorPanel.Height = 176;
        vendorPanel.Padding = new Padding(16);
        vendorPanel.FillColor = Color.White;
        vendorPanel.Visible = false;
        vendorPanel.Controls.Add(vendorHeading);
        vendorPanel.Controls.Add(vendorNameLabel);
        vendorPanel.Controls.Add(vendorNameBox);
        vendorPanel.Controls.Add(category1Label);
        vendorPanel.Controls.Add(category1Box);
        vendorPanel.Controls.Add(category2Label);
        vendorPanel.Controls.Add(category2Box);
        vendorPanel.Controls.Add(category3Label);
        vendorPanel.Controls.Add(category3Box);

        // vendorHeading
        vendorHeading.Name = "vendorHeading";
        vendorHeading.Text = "ROLE DETAILS";
        vendorHeading.Location = new Point(16, 10);
        vendorHeading.Size = new Size(484, 25);
        vendorHeading.Font = new Font("Segoe UI", 9F);
        vendorHeading.ForeColor = Color.FromArgb(107, 114, 128);

        // vendorNameLabel
        vendorNameLabel.Name = "vendorNameLabel";
        vendorNameLabel.Text = "Business";
        vendorNameLabel.Location = new Point(16, 37);
        vendorNameLabel.Size = new Size(484, 22);
        vendorNameLabel.Font = new Font("Segoe UI", 9F);
        vendorNameLabel.ForeColor = Color.FromArgb(37, 35, 52);

        // vendorNameBox
        vendorNameBox.Name = "vendorNameBox";
        vendorNameBox.AccessibleName = "Business";
        vendorNameBox.Location = new Point(16, 59);
        vendorNameBox.Size = new Size(484, 38);

        // category1Label
        category1Label.Name = "category1Label";
        category1Label.Text = "Category 1";
        category1Label.Location = new Point(16, 102);
        category1Label.Size = new Size(150, 22);
        category1Label.Font = new Font("Segoe UI", 9F);
        category1Label.ForeColor = Color.FromArgb(37, 35, 52);

        // category1Box
        category1Box.Name = "category1Box";
        category1Box.AccessibleName = "Category 1";
        category1Box.Location = new Point(16, 124);
        category1Box.Size = new Size(150, 38);

        // category2Label
        category2Label.Name = "category2Label";
        category2Label.Text = "Category 2";
        category2Label.Location = new Point(184, 102);
        category2Label.Size = new Size(150, 22);
        category2Label.Font = new Font("Segoe UI", 9F);
        category2Label.ForeColor = Color.FromArgb(37, 35, 52);

        // category2Box
        category2Box.Name = "category2Box";
        category2Box.AccessibleName = "Category 2";
        category2Box.Location = new Point(184, 124);
        category2Box.Size = new Size(150, 38);

        // category3Label
        category3Label.Name = "category3Label";
        category3Label.Text = "Category 3";
        category3Label.Location = new Point(352, 102);
        category3Label.Size = new Size(150, 22);
        category3Label.Font = new Font("Segoe UI", 9F);
        category3Label.ForeColor = Color.FromArgb(37, 35, 52);

        // category3Box
        category3Box.Name = "category3Box";
        category3Box.AccessibleName = "Category 3";
        category3Box.Location = new Point(352, 124);
        category3Box.Size = new Size(150, 38);

        // footer
        footer.Name = "footer";
        footer.Dock = DockStyle.Bottom;
        footer.Height = 108;
        footer.BackColor = Color.FromArgb(247, 247, 250);
        footer.Controls.Add(errorLabel);
        footer.Controls.Add(saveButton);
        footer.Controls.Add(cancelButton);

        // errorLabel
        errorLabel.Name = "errorLabel";
        errorLabel.Dock = DockStyle.Top;
        errorLabel.Height = 54;
        errorLabel.ForeColor = Color.FromArgb(217, 45, 32);
        errorLabel.Font = new Font("Segoe UI", 9F);
        errorLabel.AutoEllipsis = true;

        // saveButton
        saveButton.Name = "saveButton";
        saveButton.Text = "Save";
        saveButton.Location = new Point(398, 60);
        saveButton.Size = new Size(116, 42);

        // cancelButton
        cancelButton.Name = "cancelButton";
        cancelButton.Text = "Cancel";
        cancelButton.Location = new Point(268, 60);
        cancelButton.Size = new Size(116, 42);
        cancelButton.DialogResult = DialogResult.Cancel;

        // PersonDialog
        Name = "PersonDialog";
        Text = "Festify - Person";
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(247, 247, 250);
        Font = new Font("Segoe UI", 10F);
        ClientSize = new Size(570, 650);
        StartPosition = FormStartPosition.CenterParent;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ShowInTaskbar = false;
        Padding = new Padding(24);
        AcceptButton = saveButton;
        CancelButton = cancelButton;
        Controls.Add(contentPanel);
        Controls.Add(footer);
        Controls.Add(titleLabel);
        footer.ResumeLayout(false);
        vendorPanel.ResumeLayout(false);
        crewPanel.ResumeLayout(false);
        performerPanel.ResumeLayout(false);
        contact.ResumeLayout(false);
        contentPanel.ResumeLayout(false);
        ResumeLayout(false);
    }
}
