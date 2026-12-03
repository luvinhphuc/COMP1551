using Festify.Data;
using Festify.Views;
using Microsoft.VisualStudio.TestTools.UnitTesting;
using Festify.Models;
using Festify.Repositories;
using Festify.Services;
using MySqlConnector;

namespace Festify.Tests;

[TestClass]
public sealed class PeopleTests
{
    [TestMethod]
    public void PerformerAcceptsOneOrTwoSavedGenres()
    {
        var service = new PersonService(new FixtureRepository());
        var person = new Performer("Artist", "0", "p@example.com", 20);
        Assert.IsNotNull(service.Save(person));
        var genres = service.GetLookups().Genres;
        person.SetGenres(genres.Take(1));
        Assert.IsNull(service.Save(person));
        person.SetGenres(genres.Take(2));
        Assert.IsNull(service.Save(person));
        person.SetGenres(genres.Take(3));
        Assert.IsNotNull(service.Save(person));
        person.SetGenres([new Genre("Missing", 99), new Genre("Pop", 1)]);
        Assert.IsNotNull(service.Save(person));
    }

    [TestMethod]
    [DataRow("FullTime", 25, true)]
    [DataRow("FullTime", 24, false)]
    [DataRow("PartTime", 24, true)]
    [DataRow("PartTime", 25, false)]
    public void CrewHours(string type, int hours, bool valid)
    {
        Crew MakeCrew() => new("Crew", "0", "c@example.com", "Transport", 10, type, hours);
        if (valid) Assert.IsNull(new PersonService(new FixtureRepository()).Save(MakeCrew()));
        else Assert.ThrowsException<ArgumentException>(() => MakeCrew());
    }

    [TestMethod]
    public void VendorAcceptsOneToThreeCategoriesAndRejectsNone()
    {
        var service = new PersonService(new FixtureRepository());
        var person = new Vendor("Vendor", "0", "v@example.com", "Shop");
        Assert.IsNotNull(service.Save(person));
        var categories = service.GetLookups().Categories;
        person.SetCategories(categories.Take(Vendor.MinimumCategoryCount));
        Assert.IsNull(service.Save(person));
        person.SetCategories(categories.Take(Vendor.MaximumCategoryCount));
        Assert.IsNull(service.Save(person));
    }

    [TestMethod]
    [DataRow("vi-VN", "12,50", "12.50")]
    [DataRow("en-US", "12.50", "12,50")]
    public void DialogReadsLocalDecimalSeparator(string culture, string valid, string invalid)
    {
        var previous = System.Globalization.CultureInfo.CurrentCulture;
        try
        {
            System.Globalization.CultureInfo.CurrentCulture = new System.Globalization.CultureInfo(culture);
            Assert.AreEqual(12.50m, PersonDialog.ReadMoney(valid, "Fee"));
            Assert.ThrowsException<FormatException>(() => PersonDialog.ReadMoney(invalid, "Fee"));
        }
        finally { System.Globalization.CultureInfo.CurrentCulture = previous; }
    }

    private static IReadOnlyList<Person> FilterFixture() => new Person[]
    {
        new Performer("Alice Artist", "0900", "alice@example.com", 15000000m, 1),
        new Crew("Bob Stagehand", "0901", "bob@example.com", "Stage", 16.5m, "FullTime", 40, 12),
        new Vendor("Carol Owner", "0902", "carol@example.com", "Taco Hub", 3)
    };

    [TestMethod]
    [DataRow("Crew", "", new int[] { 12 })]
    [DataRow("All", "lic", new int[] { 1 })]
    [DataRow("All", "ALICE@", new int[] { 1 })]
    [DataRow("All", " 012 ", new int[] { 12 })]
    [DataRow("Vendor", "example", new int[] { 3 })]
    [DataRow("All", "  ", new int[] { 1, 12, 3 })]
    [DataRow("Crew", "Alice", new int[] { })]
    [DataRow("All", "2", new int[] { })]
    public void Filter(string role, string query, int[] expected)
    {
        var people = FilterFixture();
        var actual = PersonService.Filter(people, role, query);
        Assert.IsTrue(actual.Select(person => person.PersonID).SequenceEqual(expected), "Unexpected matching IDs.");
        //filtering keeps the original records in their original order
        Assert.IsTrue(people.Count == 3 && actual.All(person => people.Contains(person)), "Filtering mutated or copied people.");
    }

    [TestMethod]
    public void PersonProjections()
    {
        var people = FilterFixture();
        ((Performer)people[0]).SetGenres(new[] { new Genre("Pop", 1), new Genre("Acoustic", 2) });
        ((Vendor)people[2]).SetCategories(new[] { new ProductCategory("Food", 1), new ProductCategory("Drinks", 2) });
        //check the columns for each role through the shared person type
        string[][] expected =
        {
            new[] { "1", "Alice Artist", "0900", "alice@example.com", 15000000m.ToString("N2"), "Pop, Acoustic" },
            new[] { "12", "Bob Stagehand", "0901", "bob@example.com", "Stage", 16.5m.ToString("N2"), "FullTime", "40", 660m.ToString("N2") },
            new[] { "3", "Carol Owner", "0902", "carol@example.com", "Taco Hub", "Food, Drinks" }
        };
        string[][] labels = { new[] { "Fee", "Genres" },
            new[] { "Department", "Rate/h", "Type", "Hrs/wk", "Weekly cost" }, new[] { "Business", "Categories" } };
        for (int i = 0; i < people.Count; i++)
        {
            Person person = people[i];
            Assert.IsTrue(PeopleTable.Columns(person.Role).Select(c => c.Text(person)).SequenceEqual(expected[i]), $"Incorrect {person.Role} grid projection.");
            Assert.IsTrue(PeopleTable.Columns("All").Select(c => c.Text(person)).SequenceEqual(new[] { person.PersonID.ToString(), person.FullName,
                person.Role, person.PhoneNumber, person.Email }), "Incorrect All projection.");
            var fields = PeopleTable.Details(person);
            Assert.IsTrue(fields.Take(2).SequenceEqual(new[] {
                new PersonDetailField("CONTACT", "Phone", person.PhoneNumber),
                new PersonDetailField("CONTACT", "Email", person.Email) }), "Contact details differ.");
            Assert.IsTrue(fields.Skip(2).All(field => field.Group == "ROLE DETAILS"), "Incorrect role group.");
            Assert.IsTrue(fields.Skip(2).Select(field => field.Label).SequenceEqual(labels[i]), "Role labels differ.");
            Assert.IsTrue(fields.Skip(2).Select(field => field.Value).SequenceEqual(expected[i].Skip(4)), "Role values differ.");
        }
    }

    [TestMethod]
    public void DuplicateEmail()
    {
        var repo = new FixtureRepository { EmailAlreadyExists = true };
        var crew = new Crew("Crew", "0", "c@example.com", "Sound", 1, "FullTime", 25);
        Assert.IsTrue(new PersonService(repo).Save(crew)!.Contains("email"));
        Assert.AreEqual(0, repo.CreateCalls);
    }

    [TestMethod]
    public void SaveAndEdit()
    {
        var repo = new FixtureRepository();
        var service = new PersonService(repo);
        var person = new Performer("Artist", "00", "a@example.com", 100);
        person.SetGenres(service.GetLookups().Genres.Take(2));
        Assert.IsNull(service.Save(person));
        Assert.AreEqual(1, repo.CreateCalls);
        var saved = (Performer)service.GetById(1)!;
        saved.SetGenres(person.Genres.Take(1));
        saved.Fee = 125;
        Assert.IsNull(service.Save(saved));
        Assert.AreEqual(125m, ((Performer)service.GetById(1)!).Fee);
        Assert.AreEqual(1, ((Performer)service.GetById(1)!).Genres.Count);
        Assert.IsNull(service.GetById(999));
    }

    [TestMethod]
    public void Delete()
    {
        var repo = new FixtureRepository();
        Assert.IsTrue(new PersonService(repo).Delete(1));
        Assert.AreEqual(1, repo.DeleteCalls);
    }

    [TestMethod]
    public void ModelStringLength()
    {
        var person = new Performer("Artist", new string('1', 18) + "😀", "artist@example.com", 1m);
        Assert.IsTrue(person.PhoneNumber.Length == 20, "A 20-unit phone number should be accepted.");
        Assert.ThrowsException<ArgumentException>(() => person.PhoneNumber = new string('1', 19) + "😀");
    }

    [TestMethod]
    public void UnavailableDatabase()
    {
        var repository = new FixtureRepository { FailOnRead = true };
        Assert.ThrowsException<IOException>(() => new PersonService(repository).GetAll());
    }

    [TestMethod]
    public void DatabaseConfiguration()
    {
        string[] keys = { "DB_HOST", "DB_PORT", "DB_DATABASE", "DB_USER", "DB_PASSWORD" };
        string?[] previous = keys.Select(Environment.GetEnvironmentVariable).ToArray();
        string testUser = "user_" + Guid.NewGuid().ToString("N");
        string testPassword = Guid.NewGuid().ToString("N");
        try
        {
            //supply every connection setting so the test is independent of local credentials
            string[] values = { "127.0.0.1", "3309", "festifydb", testUser, testPassword };
            for (int i = 0; i < keys.Length; i++)
                Environment.SetEnvironmentVariable(keys[i], values[i]);
            var builder = new MySqlConnectionStringBuilder(DatabaseConnection.BuildConnectionString());
            Assert.IsTrue(builder.UserID == testUser, "Environment username was not used.");
            Assert.IsTrue(builder.Password == testPassword, "Environment password was not used.");
            Assert.IsTrue(builder.Server == "127.0.0.1" && builder.Port == 3309 && builder.Database == "festifydb",
                "Environment database endpoint was not used.");
        }
        finally
        {
            for (int i = 0; i < keys.Length; i++)
                Environment.SetEnvironmentVariable(keys[i], previous[i]);
        }

    }

    [TestMethod]
    public void PeopleCsv()
    {
        var service = new PersonService(new FixtureRepository());
        string path = Path.Combine(Path.GetTempPath(), "festify-people-" + Guid.NewGuid() + ".csv");
        try
        {
            foreach (string role in new[] { "All", "Performer", "Crew", "Vendor" })
            {
                var people = PersonService.Filter(FilterFixture(), role, "");
                PeopleTable.ExportCsv(path, role, people);
                var lines = File.ReadAllLines(path);
                Assert.IsTrue(lines.Length == people.Count + 1 && lines[0] == string.Join(",", PeopleTable.Columns(role).Select(c => c.Heading)), "Export schema or row count differs from filter.");
            }
            var filtered = PersonService.Filter(FilterFixture(), "All", "bob");
            PeopleTable.ExportCsv(path, "All", filtered);
            Assert.IsTrue(File.ReadAllText(path).Contains("Bob Stagehand") && !File.ReadAllText(path).Contains("Alice"), "Query was ignored.");
            var person = new Vendor("=formula", "+841234", "test@example.com", "Café, \"Live\"", 5);
            PeopleTable.ExportCsv(path, "Vendor", [person]);
            string csv = File.ReadAllText(path);
            Assert.IsTrue(csv.Contains("'=formula") && csv.Contains("'+841234") && csv.Contains("Café, \"\"Live\"\""), "Text escaping or formula protection failed.");
            Assert.IsTrue(File.ReadAllBytes(path).Take(3).SequenceEqual(new byte[] { 0xEF, 0xBB, 0xBF }), "Missing UTF-8 BOM.");
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void Csv()
    {
        //combine quotes, a comma and a line break to exercise escaping within one cell
        var repo = new FixtureRepository { People = new Person[] { new Performer( "Acoustic, \"Live\"\nSet", "0", "p@example.com", 2m, 7) } };
        var service = new ReportService(repo);
        string path = Path.Combine(Path.GetTempPath(), "festify-report-test-" + Guid.NewGuid() + ".csv");
        try
        {
            var snapshot = ReportPresentation.Build(service.Get(ReportKind.BudgetOverview));
            snapshot.ExportCsv(path);
            byte[] bytes = File.ReadAllBytes(path);
            Assert.IsTrue(bytes.Length > 3 && bytes[0] == 0xEF && bytes[1] == 0xBB && bytes[2] == 0xBF,
                "CSV must start with a UTF-8 BOM.");
            string csv = System.Text.Encoding.UTF8.GetString(bytes);
            Assert.IsTrue(csv.Contains("Performer,\"Acoustic, \"\"Live\"\"\nSet (#7)\",2.00,One-off"), "CSV escaping is incorrect.");
        }
        finally { if (File.Exists(path)) File.Delete(path); }
    }

    [TestMethod]
    public void Dashboard()
    {
        var performer = new Performer("Artist", "0900", "artist@example.com", 50m, 1);
        performer.SetGenres(new[] { new Genre("Pop", 1), new Genre("Rock", 2) });
        var crew = new Crew("Crew", "0901", "crew@example.com", "Stage", 10m, "FullTime", 30, 2);
        var vendor = new Vendor("Vendor", "0902", "vendor@example.com", "Shop", 3);
        vendor.SetCategories(new[] { new ProductCategory("Food", 1), new ProductCategory("Music", 2) });
        var otherVendor = new Vendor("Other vendor", "0903", "other@example.com", "Store", 4);
        otherVendor.SetCategories(new[] { new ProductCategory("Food", 1) });
        DashboardSnapshot snapshot = PersonService.BuildDashboardSnapshot(
            new Person[] { performer, crew, vendor, otherVendor }, FixtureRepository.Departments);
        Assert.IsTrue(snapshot.Performers == 1 && snapshot.Crew == 1 && snapshot.Vendors == 2,
            "Dashboard role totals are incorrect.");
        Assert.IsTrue(snapshot.TotalPeople == 4 && snapshot.TotalPerformerFees == 50m &&
            snapshot.WeeklyCrewCost == 300m && snapshot.DistinctCategoryCount == 2,
            "Dashboard aggregate totals are incorrect.");
        Assert.IsTrue(snapshot.DisplayGenres.Sum(point => point.Value) == 2 && snapshot.AdditionalGenreCount == 0, "Dashboard genre links are incorrect.");
        Assert.IsTrue(crew.WeeklyCost == 300m, "Crew weekly cost should be rate times hours.");

    }

    [TestMethod]
    public void GroupingPreservesTotal()
    {
        //tied labels determine which categories fit before the remaining values are grouped
        var input = new[] { new ChartPoint("Zulu", 2), new ChartPoint("Alpha", 2),
            new ChartPoint("Largest", 8), new ChartPoint("Beta", 2), new ChartPoint("Tail", 1),
            new ChartPoint("Last", 1) };
        var grouped = ChartGrouping.TopNWithOther(input, 5);
        Assert.IsTrue(grouped.Select(point => point.Label).SequenceEqual(new[] { "Largest", "Alpha", "Beta", "Zulu", "Other" }),
            "Ties or the five-slice limit are incorrect.");
        Assert.IsTrue(grouped.Last().Value == 2 && grouped.Sum(point => point.Value) == input.Sum(point => point.Value),
            "Other must preserve every category link.");
        Assert.IsTrue(input[0].Label == "Zulu", "Grouping must not mutate its input.");
        Assert.IsTrue(ChartGrouping.TopNWithOther(input, 1).Single() == new ChartPoint("Other", 16),
            "A single available slot must contain the total.");
    }

    [TestMethod]
    public void ChartGroupingSmall()
    {
        var input = new[] { new ChartPoint("Zero", 0), new ChartPoint("Food", 4) };
        Assert.IsTrue(ChartGrouping.TopNWithOther(input, 5).SequenceEqual(input.Reverse()), "Small series changed values.");
        Assert.IsTrue(ChartGrouping.TopNWithOther(input, 2).Count == 2, "Exactly N must retain all entries.");
        Assert.IsTrue(ChartGrouping.TopNWithOther(Array.Empty<ChartPoint>(), 5).Count == 0, "Empty input must stay empty.");
        Assert.ThrowsException<ArgumentOutOfRangeException>(() => ChartGrouping.TopNWithOther(input, 0));
    }

    [TestMethod]
    public void DashboardChartSeries()
    {
        var performer = new Performer("Artist", "0900", "artist@example.com", 1m, 1);
        //the tie at the sixth genre tests which label stays visible
        performer.SetGenres(Enumerable.Range(1, 8).Reverse().Select(i => new Genre($"Genre {i}", i)));
        var popular = new Performer("Popular", "0903", "popular@example.com", 1m, 4);
        popular.SetGenres(new[] { new Genre("Genre 8", 8) });
        var first = new Vendor("First", "0901", "first@example.com", "Shop", 2);
        first.SetCategories(Enumerable.Range(1, 7).Select(i => new ProductCategory($"Category {i}", i)));
        var second = new Vendor("Second", "0902", "second@example.com", "Store", 3);
        second.SetCategories(new[] { new ProductCategory("Category 1", 1) });
        var snapshot = PersonService.BuildDashboardSnapshot(new Person[] { performer, popular, first, second }, FixtureRepository.Departments);
        Assert.IsTrue(snapshot.DisplayGenres.Count == 6 && snapshot.AdditionalGenreCount == 2,
            "The dashboard must show six genres and count the two remaining genres.");
        Assert.IsTrue(snapshot.DisplayGenres[0] == new ChartPoint("Genre 8", 2) && snapshot.DisplayGenres[1].Label == "Genre 1" &&
            snapshot.DisplayGenres[5].Label == "Genre 5",
            "Genres must sort by descending count and then name.");
        Assert.IsTrue(snapshot.VendorCategories.Count == 5 && snapshot.VendorCategories[0] == new ChartPoint("Category 1", 2) &&
            snapshot.VendorCategories[^1] == new ChartPoint("Other", 3) && snapshot.VendorCategoryLinks == 8,
            "Vendor-category links must be grouped without losing the total.");
        var empty = PersonService.BuildDashboardSnapshot(Array.Empty<Person>(), FixtureRepository.Departments);
        Assert.IsTrue(empty.DisplayGenres.Count == 0 && empty.VendorCategories.Count == 0 && empty.VendorCategoryLinks == 0,
            "Empty snapshots must give charts empty series.");
    }

    [TestMethod]
    public void DashboardDepartments()
    {
        var crew = new Crew("Stagehand", "0901", "stage@example.com",
            "Stage", 10.25m, "FullTime", 40, 1);
        var sound = new Crew("Sound tech", "0902", "sound@example.com",
            "Sound", 2m, "PartTime", 10, 2);
        DashboardSnapshot snapshot = PersonService.BuildDashboardSnapshot(new Person[] { sound, crew }, FixtureRepository.Departments);
        Assert.IsTrue(snapshot.CrewCostByDepartment.Select(point => point.Label)
            .SequenceEqual(FixtureRepository.Departments), "Department order changed.");
        Assert.IsTrue(snapshot.CrewCostByDepartment[0].Value == 410m &&
            snapshot.CrewCostByDepartment[1].Value == 20m &&
            snapshot.CrewCostByDepartment[2].Value == 0m &&
            snapshot.CrewCostByDepartment[3].Value == 0m &&
            snapshot.CrewCostByDepartment[4].Value == 0m,
            "Department amounts must retain decimal precision and zero rows.");
    }

}
