# Festify

Festify is a Windows desktop app for music festival organizers. It keeps performer, crew, and vendor records in one place and tracks both one-time performer fees and weekly crew costs. The app uses C# and Windows Forms with Guna UI2 for the interface and MySQL for storage.

## Main screens

| Screen | What you can do |
| --- | --- |
| **Dashboard** | See how many people are in each role and how much each crew department costs per week. Explore performers by genre and vendors by product category. |
| **People** | Add, edit, or delete records. Search by ID, name, or email, filter by role, and export the filtered list to CSV. |
| **Reports** | Open *Budget overview* for individual performer fees and weekly crew costs by department. Open *Pay vs hours* to compare each crew member’s hourly rate with their weekly hours. Both reports support CSV export. |

## Run locally

You need Windows, the **.NET 10 SDK**, and **MySQL Server 8.0.16 or later**. Run the PowerShell commands below from the directory containing `Festify.slnx`.

### 1. Create the database

Run [databasescheme.sql](database/databasescheme.sql) in MySQL Workbench or the MySQL command-line client. The script creates the `festifydb` database, its tables, and five default crew departments. You can rerun it on an existing database.

To try Festify with sample records, run [sampledata.sql](database/sampledata.sql) **once on a freshly initialized database**. It uses IDs 1 through 116. Its final query should report 23 performers, 60 crew members, and 33 vendors.

### 2. Configure the connection

If `Festify/.env` does not exist yet, copy the [example configuration](Festify/.env.example).

```powershell
Copy-Item .\Festify\.env.example .\Festify\.env
```

Edit `Festify/.env` with your MySQL connection details. For a local server, the file might look like this.

```dotenv
DB_HOST=127.0.0.1
DB_PORT=3306
DB_DATABASE=festifydb
DB_USER=your_mysql_user
DB_PASSWORD='your_mysql_password'
```

Environment variables with the same names take precedence over values in `.env`.

### 3. Start Festify

```powershell
dotnet restore Festify.slnx
.\Start-Festify.ps1
```

Festify opens on the **Dashboard**. If MySQL is offline, start the database service and select **Refresh**. If you change the connection settings, restart Festify to load them.

## Run the tests

```powershell
dotnet build Festify.slnx
dotnet test Festify.slnx
```

The MSTest suite covers record management, filtering, dashboard totals, reports, and CSV output. It uses an in-memory repository, so you can run the tests without starting MySQL.

## Code structure

When you save a record, a form in [Views](Festify/Views) passes the request to [Controllers](Festify/Controllers). The controller calls [Services](Festify/Services) to validate the data. The repository in [Repositories](Festify/Repositories) saves the person and their role-specific details in a single MySQL transaction. The `Performer`, `Crew`, and `Vendor` classes are in [Models](Festify/Models).

See the [database diagram](diagrams/ERD.png) for table relationships, the [class diagram](diagrams/Class%20Diagram.png) for the application model, and the [use case diagram](diagrams/Use%20Case.png) for user interactions.

<details>
<summary>Updating crew departments in older databases</summary>

Festify reads department names and their display order from the `department` table. To add a department, insert a row with its `DepartmentName` and `SortOrder`.

If `SHOW CREATE TABLE festifydb.crew` lists the `chk_crew_department` constraint, run the schema script from step 1. Then run the following migration once so the `crew` table accepts new departments.

```sql
USE festifydb;
ALTER TABLE crew
    DROP CHECK chk_crew_department,
    ADD FOREIGN KEY (Department) REFERENCES department (DepartmentName);
```

</details>
