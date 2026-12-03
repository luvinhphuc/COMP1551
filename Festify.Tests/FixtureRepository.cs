using Festify.Models;
using Festify.Repositories;

namespace Festify.Tests;

internal sealed class FixtureRepository : IPersonRepository
{
    internal IReadOnlyList<Person> People { get; set; } = [
        new Performer("Echo", "1", "echo@example.com", 100, 5),
        new Performer("Alpha", "2", "alpha@example.com", 340, 1),
        new Performer("Charlie", "3", "charlie@example.com", 180, 3),
        new Performer("Bravo", "4", "bravo@example.com", 240, 2),
        new Performer("Delta", "5", "delta@example.com", 140, 4),
        new Crew("Alice", "1", "alice@example.com", "Stage", 10, "FullTime", 35, 11),
        new Crew("Bob", "2", "bob@example.com", "Stage", 10, "FullTime", 35, 12),
        new Crew("Cara", "3", "cara@example.com", "Stage", 15, "PartTime", 20, 13),
        new Crew("Dan", "4", "dan@example.com", "Sound", 20, "FullTime", 30, 14)
    ];
    internal bool FailOnRead { get; set; }
    internal int Reads { get; private set; }
    internal bool EmailAlreadyExists { get; init; }
    internal int CreateCalls { get; private set; }
    internal int DeleteCalls { get; private set; }

    //count reads so tests can detect an unexpected second query
    public IReadOnlyList<Person> GetAll()
    {
        Reads++;
        return FailOnRead ? throw new IOException("Database offline") : People;
    }

    internal static IReadOnlyList<string> Departments { get; } =
        ["Stage", "Sound", "Lighting", "Security", "Volunteer", "Transport"];

    public (IReadOnlyList<Person> People, IReadOnlyList<string> Departments) GetAllWithDepartments() =>
        (GetAll(), Departments);

    public PersonLookups GetLookups() => new(
        [new Genre("Pop", 1), new Genre("Rock", 2), new Genre("Jazz", 3)],
        [new ProductCategory("Food", 1), new ProductCategory("Drinks", 2), new ProductCategory("Merchandise", 3)],
        Departments);

    public bool EmailExists(string email, int excludingID) => EmailAlreadyExists;
    public Person? GetById(int id) => People.FirstOrDefault(p => p.PersonID == id);
    public int Create(Person person) { CreateCalls++; return 1; }
    public void Update(Person person) => People = People.Where(p => p.PersonID != person.PersonID).Append(person).ToArray();
    public bool Delete(int id) { DeleteCalls++; return true; }
}
