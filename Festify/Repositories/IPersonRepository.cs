using Festify.Models;

namespace Festify.Repositories
{
    //the person editor uses these lookups
    //to offer valid choices for each role
    public sealed record PersonLookups(IReadOnlyList<Genre> Genres,
        IReadOnlyList<ProductCategory> Categories, IReadOnlyList<string> Departments);

    //services request domain objects through this interface
    //the application uses mysql and tests can
    //supply a repository backed by in-memory records
    public interface IPersonRepository
    {
        //a single collection can hold performers, crew
        //and vendors while preserving their concrete
        //types for role-specific operations
        IReadOnlyList<Person> GetAll();
        //reports also need the configured departments
        //so they can include those with no assigned crew
        (IReadOnlyList<Person> People, IReadOnlyList<string> Departments) GetAllWithDepartments();
        //a missing id is a normal lookup result
        //that the controller can report to the user
        Person? GetById(int personID);
        PersonLookups GetLookups();
        //an edited person may keep their own email address,
        //so callers pass their id to exclude it
        bool EmailExists(string email, int excludingID);
        //a successful insert returns the new
        //id assigned to the shared contact row
        int Create(Person person);
        void Update(Person person);
        //the return value distinguishes a deleted
        //record from one that was already gone
        bool Delete(int personID);
    }

}
