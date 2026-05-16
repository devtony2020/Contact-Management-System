# Contact Management System (CMS)

A simple ASP.NET MVC Contact Management System for storing and managing contacts.

## Features
- Add, edit, and delete contacts
- Search and paginate contact lists
- User authentication (ASP.NET Identity)

## Tech Stack
- ASP.NET MVC 5
- Entity Framework 6 (Code First Migrations)
- OWIN / Microsoft.Owin

## Requirements
- Windows
- Visual Studio 2017 or later (with ASP.NET workload)
- SQL Server or LocalDB

## Setup & Run (Visual Studio)
1. Open the solution: `CMS.sln` in Visual Studio.
2. Restore NuGet packages (Visual Studio will usually restore automatically).
3. Update the database connection string in `Web.config` if needed.
4. In Package Manager Console, run `Update-Database` to apply EF migrations.
5. Set `CMS` as the startup project and run the solution (IIS Express).

## Running Migrations (Package Manager Console)
```
Enable-Migrations
Update-Database
```

## Contributing
Please open issues or submit pull requests. Keep changes focused and include tests where appropriate.

## License
This project does not include a license file. Add one if you intend to make the repository public.

---
If you'd like, I can also: update the connection-string placeholder, add a LICENSE, or create a development Dockerfile for consistency.