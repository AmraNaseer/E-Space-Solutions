# E-Space Solutions – Mars Colonisation Database Management System

A C# Windows Forms application with a Microsoft SQL Server relational database, developed as an academic Database Design and Development project. The scenario models the information management needs of a fictional Mars colonisation programme.

## Project overview

The system supports the recording and management of colonists, dependents, pilots, E-Jets, trips, colony houses and job assignments. It includes role-oriented screens for data entry, administrators, pilots, colonists and the colony superintendent.

## Main modules

- Colonist and dependent records
- Pilot and E-Jet details
- Trip scheduling and trip history
- Colony house records
- Job assignment data
- Administrator and superintendent report screens

## Technology

- C#
- Windows Forms (.NET Framework 4.5 project configuration)
- Microsoft SQL Server / SQL Server Management Studio
- Visual Studio

## Repository structure

```text
E-Space-Solutions/
├── src/                 # Visual Studio solution and C# Windows Forms source
├── database/            # SQL database creation and sample-data script
├── screenshots/         # Selected application screenshots from the project report
├── README.md
└── .gitignore
```

## Setup notes

1. Install a compatible version of Visual Studio with .NET Framework desktop development support.
2. Install Microsoft SQL Server and SQL Server Management Studio.
3. Review `database/E-Space-Solutions.sql` and execute it in SQL Server to create the `ESpace_Solutions` database and its sample tables/data.
4. Open `src/E-Space Solution Application.sln` in Visual Studio.
5. Update the connection string in `src/WindowsFormsApplication1/App.config` to use your own SQL Server instance. The committed configuration uses the placeholder `YOUR_SQL_SERVER_NAME`.
6. Build the solution in Visual Studio.

## Screenshots

### Login screen

![Login screen](screenshots/01-login-screen.png)

### User role menu

![User role menu](screenshots/02-user-role-menu.png)

### Colonist and dependents

![Colonist and dependents](screenshots/03-colonist-and-dependents.png)

### Pilots and E-Jets

![Pilots and E-Jets](screenshots/04-pilots-and-jets.png)

### House management

![House management](screenshots/05-house-management.png)

### Trip management

![Trip management](screenshots/06-trip-management.png)

### Administrator reports

![Administrator reports](screenshots/07-administrator-reports.png)

### Superintendent reports

![Superintendent reports](screenshots/08-superintendent-reports.png)

## Security and limitations

- Connection strings and example login values in the source have been replaced with placeholders for public sharing. Authentication in this academic project is demonstration-level and should not be treated as production-ready security. Configure a secure authentication approach before using the application beyond a learning/demo environment.
- The SQL script contains example records. Review and replace sample personal/contact details before using the database in a real environment.
- This package has been cleaned for repository sharing, but it has not been compiled or runtime-tested in this environment.
- Supporting assignment PDFs are intentionally not included; they were used only as reference material for this README and screenshots.

## Academic project

Developed by Fathima Amra as an individual academic project.
