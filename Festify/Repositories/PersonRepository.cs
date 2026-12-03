using Festify.Data;
using Festify.Models;
using MySqlConnector;

namespace Festify.Repositories
{
    //translate between festival objects and the tables
    //that store their contact, role and lookup data
    //the rest of the application works with people
    //and their linked records through the repository interface
    public sealed class PersonRepository : IPersonRepository
    {
        //configured sort order is shared by department choices
        //in the editor and department totals in reports
        private const string DepartmentSql = "SELECT DepartmentName FROM department ORDER BY SortOrder, DepartmentName;";
        private readonly DatabaseConnection database;

        public PersonRepository(DatabaseConnection database)
        {
            this.database = database;
        }

        //the people page needs complete records for searching,
        //role columns and the selected person's details
        public IReadOnlyList<Person> GetAll()
        {
            //the same mapping is used for a list
            //and a single edit so role details do not
            //depend on which screen requested them
            return Read(null);
        }

        //dashboard and budget reports also
        //need departments with no crew
        //passing a list asks the same read
        //operation to fetch those department names
        public (IReadOnlyList<Person> People, IReadOnlyList<string> Departments) GetAllWithDepartments()
        {
            var departments = new List<string>();
            return (Read(null, departments), departments); //the optional list is populated during the read
        }

        //editing and deleting use a saved id
        //because names can change and two people can share a name
        public Person? GetById(int personID)
        {
            IReadOnlyList<Person> people = Read(personID);
            //an empty result becomes a missing-person result
            //that the editor can handle after a concurrent deletion
            return people.SingleOrDefault();
        }

        //a null id requests the full list while a supplied
        //id restricts the person and link queries together
        private IReadOnlyList<Person> Read(int? personID, List<string>? departments = null)
        {
            using var connection = database.Open();
            //read one object per person
            //before looking up their many-to-many links
            //joining the genres directly into the main result
            //would repeat a performer for each matching genre
            Dictionary<int, Person> people = ReadPeople(connection, personID);
            //fetch the genre labels along with their ids
            //so the editor can display a label
            //and restore a saved selection
            Dictionary<int, List<Genre>> genres = ReadLinks(connection, personID, @"
                SELECT pg.PersonID, g.GenreID, g.GenreName FROM performergenre pg
                JOIN genre g ON g.GenreID = pg.GenreID
                WHERE (@ID IS NULL OR pg.PersonID = @ID) ORDER BY g.GenreName;", (name, id) => new Genre(name, id));
            Dictionary<int, List<ProductCategory>> categories = ReadLinks(connection, personID, @"
                SELECT vc.PersonID, c.CategoryID, c.CategoryName FROM vendorcategory vc
                JOIN productcategory c ON c.CategoryID = vc.CategoryID
                WHERE (@ID IS NULL OR vc.PersonID = @ID) ORDER BY c.CategoryName;", (name, id) => new ProductCategory(name, id));
            //attach the grouped links after the readers have
            //finished so every link can find its owner by id
            AttachLinks(people, genres, categories);
            //the ordinary people list can skip
            //the department catalogue query
            if (departments != null)
                departments.AddRange(ReadDepartments(connection));
            return people.Values.ToList();
        }

        private static Dictionary<int, Person> ReadPeople(MySqlConnection connection,
            int? personID)
        {
            var people = new Dictionary<int, Person>();
            //start from the shared contact table so missing subtype
            //rows remain visible to the consistency check below
            const string peopleSql = @"
                SELECT p.PersonID, p.FullName, p.PhoneNumber, p.Email, p.Role,
                       f.Fee, c.Department, c.HourlyRate, c.EmploymentType, c.WeeklyHours, v.VendorName
                FROM person p
                LEFT JOIN performer f ON f.PersonID = p.PersonID
                LEFT JOIN crew c ON c.PersonID = p.PersonID
                LEFT JOIN vendor v ON v.PersonID = p.PersonID
                WHERE (@ID IS NULL OR p.PersonID = @ID)
                ORDER BY p.PersonID;";
            //read the shared row before examining role fields
            //because a null joined value is meaningful when a role
            //row is missing
            using (var command = Command(connection, null, peopleSql, ("@ID", personID)))
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    int id = reader.GetInt32(0);
                    string name = reader.GetString(1), phone = reader.GetString(2), email = reader.GetString(3);
                    string role = reader.GetString(4);
                    //the role column determines
                    //which concrete class to construct
                    //check a required subtype column
                    //before reading its values from the outer join
                    Person person;
                    if (role == "Performer" && !reader.IsDBNull(5))
                    {
                        person = new Performer(name, phone, email, reader.GetDecimal(5), id);
                    }
                    else if (role == "Crew" && !reader.IsDBNull(6))
                    {
                        person = new Crew(name, phone, email, reader.GetString(6),
                            reader.GetDecimal(7), reader.GetString(8), reader.GetInt32(9), id);
                    }
                    else if (role == "Vendor" && !reader.IsDBNull(10))
                    {
                        person = new Vendor(name, phone, email, reader.GetString(10), id);
                    }
                    else
                    {
                        //a contact with missing role
                        //details cannot be edited reliably,
                        //so surface its id for diagnosis
                        throw new InvalidOperationException(
                            $"PersonID {id} has missing or inconsistent role data. Check the database.");
                    }
                    //the person id is the same
                    //key used in both link tables
                    people.Add(id, person);
                }
            }
            return people;
        }

        //the department table was introduced
        //after the original crew schema
        //inspect the schema before choosing how to load the list
        private static IReadOnlyList<string> ReadDepartments(MySqlConnection connection)
        {
            using var tableCheck = Command(connection, null,
                "SELECT COUNT(*) FROM information_schema.tables " +
                "WHERE table_schema = DATABASE() AND table_name = 'department';");
            bool hasDepartmentTable = Convert.ToInt64(tableCheck.ExecuteScalar()) > 0;
            //prefer the configured list even
            //when a department has no staff so the editor
            //and report can still show that department
            if (hasDepartmentTable)
            {
                using var command = Command(connection, null, DepartmentSql);
                using var reader = command.ExecuteReader();
                var departments = new List<string>();
                while (reader.Read()) departments.Add(reader.GetString(0));
                return departments;
            }

            //older installations store department
            //names directly on crew records
            var originalDepartments = new List<string> { "Stage", "Sound", "Lighting", "Security", "Volunteer" };
            using (var command = Command(connection, null,
                "SELECT DISTINCT Department FROM crew ORDER BY Department;"))
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                {
                    string department = reader.GetString(0);
                    //preserve the original five choices
                    //and append any additional department
                    //names found in crew records
                    if (!originalDepartments.Contains(department, StringComparer.OrdinalIgnoreCase))
                        originalDepartments.Add(department);
                }
            }
            return originalDepartments;
        }

        //both link queries return the owner id
        //followed by the lookup id and its label
        //the supplied factory builds a genre
        //or a product category from that shared row shape
        //fetching all links of one kind in a single query avoids
        //sending an extra database request for each performer or
        //vendor in the list
        private static Dictionary<int, List<T>> ReadLinks<T>(MySqlConnection connection, int? personID,
            string sql, Func<string, int, T> create)
        {
            var links = new Dictionary<int, List<T>>();
            using var command = Command(connection, null, sql, ("@ID", personID));
            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                int id = reader.GetInt32(0); //the first result column is always the owning person id
                //one person can have several links,
                //so collect their rows under the same owner id
                if (!links.TryGetValue(id, out var items))
                    links[id] = items = new List<T>();
                items.Add(create(reader.GetString(2), reader.GetInt32(1)));
            }
            return links;
        }

        //a shared genre can appear in several owners' lists,
        //but it identifies the same saved genre in each of them
        private static void AttachLinks(Dictionary<int, Person> people, Dictionary<int, List<Genre>> genres,
            Dictionary<int, List<ProductCategory>> categories)
        {
            //a person without link rows keeps an empty selection
            //and can still be displayed or edited
            foreach (var person in people.Values)
            {
                if (person is Performer performer && genres.TryGetValue(person.PersonID, out var linkedGenres))
                    performer.SetGenres(linkedGenres);
                if (person is Vendor vendor && categories.TryGetValue(person.PersonID, out var linkedCategories))
                    vendor.SetCategories(linkedCategories);
            }
        }

        //load the full catalogues for editing
        //so the choices also include items nobody has selected yet
        public PersonLookups GetLookups()
        {
            using var connection = database.Open();
            var genres = new List<Genre>();
            var categories = new List<ProductCategory>();
            using (var command = Command(connection, null, "SELECT GenreID, GenreName FROM genre ORDER BY GenreName;"))
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                    genres.Add(new Genre(reader.GetString(1), reader.GetInt32(0)));
            }
            using (var command = Command(connection, null, "SELECT CategoryID, CategoryName FROM productcategory ORDER BY CategoryName;"))
            {
                using var reader = command.ExecuteReader();
                while (reader.Read())
                    categories.Add(new ProductCategory(reader.GetString(1), reader.GetInt32(0)));
            }
            //crew department choices follow the same
            //ordering as the dashboard and budget breakdown
            return new PersonLookups(genres, categories, ReadDepartments(connection));
        }

        //the comparison excludes one saved id for edits
        //and excludes zero for additions,
        //which leaves all saved contacts in the search
        public bool EmailExists(string email, int excludingID)
        {
            using var connection = database.Open();
            //let the database compare email
            //addresses using its configured collation
            using var command = Command(connection, null,
                "SELECT EXISTS(SELECT 1 FROM person WHERE Email = @Email AND PersonID <> @ID);",
                ("@Email", email), ("@ID", excludingID));
            return Convert.ToBoolean(command.ExecuteScalar()); //the existence query returns one value
        }

        //a new person spans a shared contact row, a role row
        //and any genre or category links
        //all writes belong to one transaction
        //so a failure cannot leave a partial record
        public int Create(Person person)
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();
            using var command = Command(connection, transaction, @"
                INSERT INTO person (FullName, PhoneNumber, Email, Role) VALUES (@Name, @Phone, @Email, @Role);
                ", ("@Name", person.FullName), ("@Phone", person.PhoneNumber), ("@Email", person.Email), ("@Role", person.Role));
            command.ExecuteNonQuery();
            //use the id generated by this insert
            //as the foreign key for its role row and links
            int id = checked((int)command.LastInsertedId);
            WriteSubtype(connection, transaction, person, id, false);
            //if inserting a link throws before this point,
            //disposing the uncommitted transaction rolls
            //back the new contact and its subtype row
            transaction.Commit();
            return id;
        }

        //an edit targets the saved id and can change contact
        //or role details while preserving the role itself
        public void Update(Person person)
        {
            using var connection = database.Open();
            using var transaction = connection.BeginTransaction();
            //lock the contact row before checking its role so
            //another transaction cannot remove it during this edit
            using (var check = Command(connection, transaction,
                "SELECT Role FROM person WHERE PersonID = @ID FOR UPDATE;", ("@ID", person.PersonID)))
            {
                var role = check.ExecuteScalar() as string;
                //a stale edit can refer to a person deleted
                //after the dialog opened
                if (role == null)
                    throw new InvalidOperationException("This person no longer exists. Refresh the list.");
                if (role != person.Role)
                    throw new InvalidOperationException("A person's role cannot be changed. Reopen the record.");
            }
            using (var command = Command(connection, transaction, @"
                UPDATE person SET FullName = @Name, PhoneNumber = @Phone, Email = @Email WHERE PersonID = @ID;
                ", ("@Name", person.FullName), ("@Phone", person.PhoneNumber), ("@Email", person.Email), ("@ID", person.PersonID)))
            {
                command.ExecuteNonQuery();
            }
            //write role changes in the same
            //transaction as the contact fields
            //so either both changes commit or neither does
            WriteSubtype(connection, transaction, person, person.PersonID, true);
            transaction.Commit();
        }

        //route by concrete type because each role
        //has different columns and link tables
        private static void WriteSubtype(MySqlConnection connection, MySqlTransaction transaction,
            Person person, int id, bool update)
        {
            if (person is Performer performer)
            {
                WritePerformer(connection, transaction, performer, id, update);
            }
            else if (person is Crew crew)
            {
                WriteCrew(connection, transaction, crew, id, update);
            }
            else if (person is Vendor vendor)
            {
                WriteVendor(connection, transaction, vendor, id, update);
            }
            else
                throw new InvalidOperationException("Unsupported person role.");
        }

        private static void WritePerformer(MySqlConnection connection, MySqlTransaction transaction,
            Performer performer, int id, bool update)
        {
            string performerSql;
            if (update)
            {
                performerSql = "UPDATE performer SET Fee = @Fee WHERE PersonID = @ID;";
            }
            else
            {
                performerSql = "INSERT INTO performer (PersonID, Fee) VALUES (@ID, @Fee);";
            }
            Execute(connection, transaction, performerSql, ("@ID", id), ("@Fee", performer.Fee));
            //on edit, remove the old genre
            //links in this transaction
            //before inserting the full replacement selection
            if (update)
            {
                Execute(connection, transaction,
                    "DELETE FROM performergenre WHERE PersonID = @ID;", ("@ID", id));
            }
            foreach (Genre genre in performer.Genres)
            {
                Execute(connection, transaction,
                    "INSERT INTO performergenre (PersonID, GenreID) VALUES (@ID, @Genre);", ("@ID", id), ("@Genre", genre.GenreID));
            }
        }

        //hours and employment type are written together
        //so the database checks the final schedule
        //a crew update needs one subtype write
        //because department is a foreign key on the crew row
        //and weekly cost is calculated from rate and hours
        private static void WriteCrew(MySqlConnection connection, MySqlTransaction transaction,
            Crew crew, int id, bool update)
        {
            string crewSql;
            if (update)
            {
                crewSql = "UPDATE crew SET Department = @Department, HourlyRate = @Rate, EmploymentType = @Type, WeeklyHours = @Hours WHERE PersonID = @ID;";
            }
            else
            {
                crewSql = "INSERT INTO crew (PersonID, Department, HourlyRate, EmploymentType, WeeklyHours) VALUES (@ID, @Department, @Rate, @Type, @Hours);";
            }
            Execute(connection, transaction, crewSql,
                ("@ID", id), ("@Department", crew.Department), ("@Rate", crew.HourlyRate),
                ("@Type", crew.EmploymentType), ("@Hours", crew.WeeklyHours));
        }

        //the vendor row holds the business name
        //while the person row holds the contact name
        //changing a stall's categories updates its links and keeps
        //the ids of shared categories stable for every other stall
        private static void WriteVendor(MySqlConnection connection, MySqlTransaction transaction,
            Vendor vendor, int id, bool update)
        {
            string vendorSql;
            if (update)
            {
                vendorSql = "UPDATE vendor SET VendorName = @Name WHERE PersonID = @ID;";
            }
            else
            {
                vendorSql = "INSERT INTO vendor (PersonID, VendorName) VALUES (@ID, @Name);";
            }
            Execute(connection, transaction, vendorSql,
                ("@ID", id), ("@Name", vendor.VendorName));
            //replace just this vendor's associations and leave
            //shared catalogue entries available to other vendors
            if (update)
            {
                Execute(connection, transaction,
                    "DELETE FROM vendorcategory WHERE PersonID = @ID;", ("@ID", id));
            }
            foreach (ProductCategory category in vendor.Categories)
            {
                Execute(connection, transaction,
                    "INSERT INTO vendorcategory (PersonID, CategoryID) VALUES (@ID, @Category);", ("@ID", id), ("@Category", category.CategoryID));
            }
        }

        //deleting the parent row cascades to its role details
        //and link rows through the schema's foreign keys
        //the shared genres and product
        //categories remain in their catalogues
        public bool Delete(int personID)
        {
            using var connection = database.Open();
            using var command = Command(connection, null,
                "DELETE FROM person WHERE PersonID = @ID;", ("@ID", personID));
            //zero affected rows means someone
            //already removed the record
            return command.ExecuteNonQuery() != 0;
        }

        //bind values as parameters so names, emails
        //and lookup ids are passed separately from the sql text
        private static MySqlCommand Command(MySqlConnection connection, MySqlTransaction? transaction,
            string sql, params (string Name, object? Value)[] parameters)
        {
            var command = connection.CreateCommand();
            command.Transaction = transaction; //reads can run without a write transaction
            command.CommandText = sql;
            //translate a missing optional id to database null
            //so the read query can select all people
            foreach (var parameter in parameters)
                command.Parameters.AddWithValue(parameter.Name, parameter.Value ?? DBNull.Value);
            return command;
        }

        //the transaction belongs to the calling save
        //operation so running a single statement
        //here never commits part of a person
        private static void Execute(MySqlConnection connection, MySqlTransaction transaction,
            string sql, params (string Name, object? Value)[] parameters)
        {
            using var command = Command(connection, transaction, sql, parameters);
            command.ExecuteNonQuery();
        }
    }
}
