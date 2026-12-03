using System.Globalization;
using Festify.Models;
using Festify.Repositories;
using Festify.Services;

namespace Festify.Views;

//this form turns user input into a performer, crew member
//or vendor and sends save requests to the controller
public partial class PersonDialog : Form
{
    private string role = "Performer";
    public event EventHandler? SaveRequested;

    public PersonDialog()
    {
        InitializeComponent();
        ApplyTheme();
        performerPanel.Visible = false;
        //take the employment types from the crew model
        //so the editor and model offer the same choices
        employmentBox.Items.AddRange(Crew.EmploymentTypes.ToArray());
        saveButton.Click += (_, e) => SaveRequested?.Invoke(this, e);
        Shown += (_, _) => fullNameBox.Focus();
    }

    private void ApplyTheme()
    {
        foreach (var panel in new[] { contact, performerPanel, crewPanel, vendorPanel })
            Theme.Card(panel);
        foreach (var input in new[] { fullNameBox, phoneBox, emailBox, feeBox, hourlyRateBox, weeklyHoursBox, vendorNameBox })
            Theme.Input(input);
        foreach (var choice in new[] { genre1Box, genre2Box, departmentBox, employmentBox, category1Box, category2Box, category3Box })
            Theme.Combo(choice);
        Theme.Button(saveButton, ButtonKind.Primary);
        Theme.Button(cancelButton);
    }

    public void Configure(string personRole, Person? person, PersonLookups lookups)
    {
        //the caller fixes the role when opening the dialog because
        //changing it would require a different subtype row in the
        //database
        role = personRole; //the role determines which subtype the save handler will build
        //use the repository's department list each time the editor
        //opens so new departments appear without changing the form
        departmentBox.Items.Clear();
        departmentBox.Items.AddRange(lookups.Departments.ToArray());
        titleLabel.Text = person == null ? $"Add {role.ToLowerInvariant()}" :
            $"Edit {role.ToLowerInvariant()} #{person.PersonID}";
        Text = "Festify - " + titleLabel.Text; //keep the window caption in sync with the operation
        //all roles share the contact fields and only the panel
        //for the selected role contributes extra fields
        performerPanel.Visible = role == "Performer";
        crewPanel.Visible = role == "Crew";
        vendorPanel.Visible = role == "Vendor";
        fullNameBox.Text = person?.FullName ?? "";
        phoneBox.Text = person?.PhoneNumber ?? "";
        emailBox.Text = person?.Email ?? "";

        //bind the available choices
        //before restoring saved selections by id
        Populate(genre1Box, lookups.Genres.Cast<object>(), nameof(Genre.GenreName));
        Populate(genre2Box, lookups.Genres.Cast<object>(), nameof(Genre.GenreName), optional: true);
        Populate(category1Box, lookups.Categories.Cast<object>(), nameof(ProductCategory.CategoryName));
        Populate(category2Box, lookups.Categories.Cast<object>(), nameof(ProductCategory.CategoryName), optional: true);
        Populate(category3Box, lookups.Categories.Cast<object>(), nameof(ProductCategory.CategoryName), optional: true);
        if (person is Performer performer)
        {
            //show the stored fee with the local decimal
            //separator so the value can be edited
            //and parsed on the same machine
            feeBox.Text = performer.Fee.ToString(CultureInfo.CurrentCulture);
            SelectGenre(genre1Box, performer.Genres.ElementAtOrDefault(0));
            SelectGenre(genre2Box, performer.Genres.ElementAtOrDefault(1));
        }
        else feeBox.Text = "0"; //initial fee for a new booking
        //restore the saved employment type and hours together when
        //editing so the defaults for a new crew member never
        //overwrite a part-time schedule
        if (person is Crew crew)
        {
            departmentBox.SelectedItem = crew.Department;
            employmentBox.SelectedItem = crew.EmploymentType;
            hourlyRateBox.Text = crew.HourlyRate.ToString(CultureInfo.CurrentCulture);
            weeklyHoursBox.Text = crew.WeeklyHours.ToString();
        }
        else
        {
            //a new crew record starts
            //at the minimum valid full-time schedule
            //and uses the first available department
            //an empty lookup has no valid default
            departmentBox.SelectedIndex = departmentBox.Items.Count > 0 ? 0 : -1;
            employmentBox.SelectedItem = "FullTime"; //match the initial weekly hours below
            hourlyRateBox.Text = "0";
            weeklyHoursBox.Text = "25";
        }
        if (person is Vendor vendor)
        {
            //show all three category slots even
            //when an older record has missing links
            vendorNameBox.Text = vendor.VendorName;
            SelectCategory(category1Box, vendor.Categories.ElementAtOrDefault(0));
            SelectCategory(category2Box, vendor.Categories.ElementAtOrDefault(1));
            SelectCategory(category3Box, vendor.Categories.ElementAtOrDefault(2));
        }
    }

    //store the lookup objects in the lists
    //so a selected label still carries its database id when saved
    private static void Populate(Guna.UI2.WinForms.Guna2ComboBox box, IEnumerable<object> items, string displayMember, bool optional = false)
    {
        box.DisplayMember = displayMember; //show the lookup label while keeping the object as the choice
        box.Items.Clear();
        if (optional) box.Items.Add("None");
        box.Items.AddRange(items.ToArray());
        box.SelectedIndex = optional ? 0 : -1;
    }

    //the editor loads lookup choices separately from the saved
    //person so an equivalent genre can be a different object
    private static void SelectGenre(Guna.UI2.WinForms.Guna2ComboBox box, Genre? value)
    {
        if (value != null)
            box.SelectedItem = box.Items.OfType<Genre>().FirstOrDefault(item => item.GenreID == value.GenreID);
    }

    private static void SelectCategory(Guna.UI2.WinForms.Guna2ComboBox box, ProductCategory? value)
    {
        if (value != null)
            box.SelectedItem = box.Items.OfType<ProductCategory>().FirstOrDefault(item => item.CategoryID == value.CategoryID);
    }

    //build a separate candidate object so closing the dialog
    //or rejecting input leaves the displayed record intact
    public Person CollectPerson(int personID)
    {
        //normalize surrounding whitespace before validating the
        //contact
        string name = fullNameBox.Text.Trim(), phone = phoneBox.Text.Trim(), email = emailBox.Text.Trim();
        switch (role)
        {
            case "Performer":
                var performer = new Performer(name, phone, email, ReadMoney(feeBox.Text, "Fee"), personID);
                //empty selections drop out here and the service
                //checks the final number of saved genre ids
                performer.SetGenres(new[] { genre1Box.SelectedItem, genre2Box.SelectedItem }.OfType<Genre>());
                return performer;
            case "Crew":
                //parse whole hours
                //before constructing the crew member
                //its constructor checks the allowed
                //range for the chosen employment type
                if (!int.TryParse(weeklyHoursBox.Text, out int hours))
                    throw new FormatException("Weekly hours must be a whole number.");
                return new Crew(name, phone, email, departmentBox.Text, ReadMoney(hourlyRateBox.Text, "Hourly rate"),
                    employmentBox.Text, hours, personID);
            case "Vendor":
                var vendor = new Vendor(name, phone, email, vendorNameBox.Text.Trim(), personID);
                //submit category objects so duplicate
                //or stale choices can be checked by id
                //even if their names match
                vendor.SetCategories(new[] { category1Box.SelectedItem, category2Box.SelectedItem,
                    category3Box.SelectedItem }.OfType<ProductCategory>());
                return vendor;
            default:
                throw new InvalidOperationException("Unsupported role.");
        }
    }

    internal static decimal ReadMoney(string text, string label)
    {
        //accept the local decimal separator but reject grouping
        //separators that could silently change the amount
        //whether an amount is negative or has too much precision
        //is checked by the model after parsing succeeds
        var styles = NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint;
        if (decimal.TryParse(text.Trim(), styles, CultureInfo.CurrentCulture, out var amount))
            return amount;
        throw new FormatException($"{label} must be a valid number using your local decimal separator.");
    }

    public void ShowError(string message)
    {
        errorLabel.Text = message;
        errorLabel.Visible = !string.IsNullOrWhiteSpace(message);
    }

    public void Complete()
    {
        //signal a successful save so the controller
        //can refresh the displayed records
        DialogResult = DialogResult.OK; //the caller can now reload the saved person
        Close();
    }
}
