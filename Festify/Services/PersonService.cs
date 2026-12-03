using System.Net.Mail;
using Festify.Models;
using Festify.Repositories;

namespace Festify.Services
{
    //controllers use this service to apply
    //the same festival rules to additions and edits
    public sealed class PersonService(IPersonRepository repository)
    {
        public IReadOnlyList<Person> GetAll() => repository.GetAll();
        public PersonLookups GetLookups() => repository.GetLookups();
        public Person? GetById(int id) => repository.GetById(id);
        //zero is the model's marker for a new person,
        //so a delete request for that id never reaches storage
        public bool Delete(int id) => id > 0 && repository.Delete(id);

        //a validation message keeps the editor
        //open with the user's entries intact
        //a null result means the write completed
        //and the controller can refresh the people list
        public string? Save(Person person)
        {
            if (string.IsNullOrWhiteSpace(person.FullName)) return "Full name is required.";
            if (string.IsNullOrWhiteSpace(person.PhoneNumber)) return "Phone number is required.";
            //accept a single bare address so a display name
            //or an address containing spaces cannot be saved
            if (!MailAddress.TryCreate(person.Email, out var address) || address.Address != person.Email ||
                !address.Host.Contains('.') || person.Email.Any(char.IsWhiteSpace))
                return "Enter a valid email address, such as name@example.com.";

            //reload the available choices at save time because
            //a lookup row can change while the dialog is open
            var lookups = GetLookups();
            switch (person)
            {
                case Performer p when p.Genres.Count < Performer.MinimumGenreCount ||
                    p.Genres.Count > Performer.MaximumGenreCount:
                    return $"Select between {Performer.MinimumGenreCount} and {Performer.MaximumGenreCount} different genres.";
                case Performer p when p.Genres.Any(g => !lookups.Genres.Any(item => item.GenreID == g.GenreID)):
                    return "One or more selected genres no longer exist. Reopen the form.";
                case Vendor v when string.IsNullOrWhiteSpace(v.VendorName):
                    return "Vendor name is required.";
                //a vendor needs at least one category and can select
                //up to the three choices shown by the editor
                //the model has already checked that ids are distinct
                case Vendor v when v.Categories.Count < Vendor.MinimumCategoryCount ||
                    v.Categories.Count > Vendor.MaximumCategoryCount:
                    return $"Select between {Vendor.MinimumCategoryCount} and {Vendor.MaximumCategoryCount} different product categories.";
                case Vendor v when v.Categories.Any(c => !lookups.Categories.Any(item => item.CategoryID == c.CategoryID)):
                    return "One or more selected categories no longer exist. Reopen the form.";
                //departments come from the repository
                //so a newly configured department can be used
                //without changing the form
                case Crew c when !lookups.Departments.Contains(c.Department):
                    return "Select an available department. Reopen the form to refresh the list.";
            }
            //excluding this person's id lets an edit retain
            //the same email while catching one used by someone else
            //the database also has a unique email key because two
            //requests can pass this check before either one commits
            if (repository.EmailExists(person.Email, person.PersonID))
                return "This email is already used by another person.";

            //the id distinguishes a new person from an edit
            //even when the name or email has changed
            if (person.PersonID == 0) repository.Create(person);
            else repository.Update(person);
            return null;
        }

        //fetch the people and the department list
        //before calculating the dashboard figures
        public DashboardSnapshot GetDashboard()
        {
            var (people, departments) = repository.GetAllWithDepartments();
            //all remaining calculations use the loaded lists
            return BuildDashboardSnapshot(people, departments);
        }

        internal static DashboardSnapshot BuildDashboardSnapshot(IReadOnlyList<Person> people, IReadOnlyList<string> departments)
        {
            ArgumentNullException.ThrowIfNull(people);
            //count each person once for the role totals
            //a person may contribute more than
            //once to a genre or category chart
            int performers = people.Count(person => person is Performer);
            int crew = people.Count(person => person is Crew);
            int vendors = people.Count(person => person is Vendor);
            //flatten the genre links so each performer
            //contributes once to each of their genres
            var genres = people.OfType<Performer>().SelectMany(person => person.Genres)
                //a performer linked to both rock and jazz adds one
                //to each genre, which is why adding chart bars need
                //not reproduce the performer headcount
                .GroupBy(genre => genre.GenreName)
                .Select(group => new ChartPoint(group.Key, group.Count()))
                .OrderByDescending(point => point.Value)
                .ThenBy(point => point.Label, StringComparer.Ordinal).ToArray();
            //count each saved category link even
            //when several vendors share the category
            var categories = people.OfType<Vendor>().SelectMany(person => person.Categories)
                .GroupBy(category => category.CategoryID)
                .Select(group => new ChartPoint(group.First().CategoryName, group.Count())).ToArray();
            //use the same crew records for the weekly total
            //and the department breakdown
            var crewPeople = people.OfType<Crew>().ToArray();
            return new DashboardSnapshot(performers, crew, vendors)
            {
                TotalPeople = people.Count,
                //the genre chart shows six names
                //and reports how many names were omitted
                DisplayGenres = genres.Take(6).ToArray(),
                //with eight genres the chart shows six names
                //and the caption accounts for the remaining two
                AdditionalGenreCount = Math.Max(0, genres.Length - 6),
                //the category chart combines smaller slices so its
                //values still add up to the total number of links
                VendorCategories = ChartGrouping.TopNWithOther(categories, 5),
                VendorCategoryLinks = categories.Sum(point => point.Value),
                TotalPerformerFees = people.OfType<Performer>().Sum(person => person.Fee),
                WeeklyCrewCost = crewPeople.Sum(person => person.WeeklyCost),
                //a category shared by four vendors
                //contributes one distinct category
                //but four links to the distribution
                //includes categories outside the visible chart
                //slices
                DistinctCategoryCount = categories.Length,
                CrewCostByDepartment = ReportService.DepartmentCosts(crewPeople, departments)
            };
        }

        //apply both filters to the loaded people
        //so typing a search does not query the database
        //a role and a search narrow each other, so searching for
        //an artist while viewing crew never exposes a performer row
        public static IReadOnlyList<Person> Filter(IReadOnlyList<Person> people, string role, string query)
        {
            string term = query.Trim();
            //numeric input can match a whole id
            //and still qualifies for a name or email search
            bool numeric = int.TryParse(term, out int id);
            //an empty search keeps everyone in the chosen role
            //and preserves the original row order
            //a numeric search such as 012 matches person id 12
            //exactly while a single digit does not match an
            //arbitrary substring of another id
            return people.Where(person =>
                (role.Equals("All", StringComparison.OrdinalIgnoreCase) ||
                 person.Role.Equals(role, StringComparison.OrdinalIgnoreCase)) &&
                (term.Length == 0 ||
                 person.FullName.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                 person.Email.Contains(term, StringComparison.OrdinalIgnoreCase) ||
                 (numeric && person.PersonID == id))).ToArray();
        }

    }
}
