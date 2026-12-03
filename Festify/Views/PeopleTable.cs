using Festify.Models;
using Festify.Services;

namespace Festify.Views;

//each column pairs a visible heading with the function
//that extracts that value from a person
internal sealed record PersonColumn(string Heading, Func<Person, string> Text);
internal sealed record PersonDetailField(string Group, string Label, string Value);

internal static class PeopleTable
{
    //the stable key used to identify edits and deletions
    private static readonly PersonColumn Id = new("ID", p => p.PersonID.ToString());
    private static readonly PersonColumn Name = new("Name", p => p.FullName);
    //shared by the grid and the contact detail group
    private static readonly PersonColumn Phone = new("Phone", p => p.PhoneNumber);
    private static readonly PersonColumn Email = new("Email", p => p.Email);

    //a role filter narrows the rows to the matching subtype
    //before these role-specific columns are evaluated
    private static PersonColumn Column<T>(string heading, Func<T, string> text) where T : Person =>
        new(heading, person => text((T)person));

    //the all-roles table uses shared contact fields
    //while each role table adds its own operational details
    //for a mixed list the role column explains what kind of record
    //each row represents, while filtering by role makes room for
    //its specific fields
    internal static PersonColumn[] Columns(string role) => role switch
    {
        "All" => [Id, Name, new("Role", p => p.Role), Phone, Email],
        "Performer" => [Id, Name, Phone, Email, Column<Performer>("Fee", p => p.Fee.ToString("N2")),
            Column<Performer>("Genres", p => string.Join(", ", p.Genres.Select(g => g.GenreName)))],
        "Crew" => [Id, Name, Phone, Email, Column<Crew>("Department", p => p.Department),
            Column<Crew>("Rate/h", p => p.HourlyRate.ToString("N2")), Column<Crew>("Type", p => p.EmploymentType),
            Column<Crew>("Hrs/wk", p => p.WeeklyHours.ToString()), Column<Crew>("Weekly cost", p => p.WeeklyCost.ToString("N2"))],
        //for vendors the contact column identifies the person
        //and the business column identifies their stall
        "Vendor" => [Id, new("Contact", p => p.FullName), Phone, Email, Column<Vendor>("Business", p => p.VendorName),
            Column<Vendor>("Categories", p => string.Join(", ", p.Categories.Select(c => c.CategoryName)))],
        _ => throw new ArgumentOutOfRangeException(nameof(role))
    };

    //the detail heading already shows the name and id,
    //so begin the field list after those two columns
    //in the all-roles view a selected vendor still gets vendor
    //details because this lookup uses the person's own role
    internal static IEnumerable<PersonDetailField> Details(Person person) =>
        Columns(person.Role).Skip(2).Select(c => new PersonDetailField(
            c == Phone || c == Email ? "CONTACT" : "ROLE DETAILS", c.Heading, c.Text(person)));

    //use the visible role columns in the same order for csv export
    internal static void ExportCsv(string path, string role, IReadOnlyList<Person> people)
    {
        //use the supplied row order so a filtered people
        //export can be compared directly with the grid
        var columns = Columns(role);
        CsvExport.Write(path, columns.Select(c => c.Heading).ToArray(),
            people.Select(p => (IReadOnlyList<string>)columns.Select(c => c.Text(p)).ToArray()));
    }
}
