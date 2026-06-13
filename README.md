# Azure SQL Course Manager

ASP.NET Core MVC web app that connects to **Azure SQL Database** and performs CRUD operations on courses using ADO.NET (`Microsoft.Data.SqlClient`).

## Features

- MVC controller with Razor views for course management
- Service layer for database access (`CourseService`)
- Full CRUD: list, create, edit, view details, delete
- Azure SQL connection with encrypted connection string

## Tech Stack

- .NET 8
- ASP.NET Core MVC
- Razor Views + Bootstrap
- Microsoft.Data.SqlClient
- Azure SQL Database

## Project Structure

```
sqlApp/
├── Controllers/CoursesController.cs
├── Models/Course.cs
├── Services/CourseService.cs
├── Views/Courses/
└── Program.cs
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Azure SQL Database with a `Courses` table

### Database Setup

Run this in Azure Portal Query editor or SSMS:

```sql
CREATE TABLE Courses (
    CourseID   INT IDENTITY(1,1) PRIMARY KEY,
    CourseName NVARCHAR(200) NOT NULL,
    Rating     DECIMAL(5,2) NOT NULL
);
```

### Configuration

Do **not** store real credentials in `appsettings.json`. Use User Secrets for local development:

```powershell
cd sqlApp
dotnet user-secrets set "ConnectionStrings:AzureSql" "Server=tcp:YOUR_SERVER.database.windows.net,1433;Initial Catalog=YOUR_DATABASE;User ID=YOUR_USER;Password=YOUR_PASSWORD;Encrypt=True;TrustServerCertificate=False;Connection Timeout=60;"
```

In Azure Portal, add your client IP under **SQL server → Networking → Firewall rules**.

### Run

```powershell
cd sqlApp
dotnet run
```

Open `https://localhost:7049`

## Azure SQL Notes

- Enable **SQL authentication** on your SQL server
- Allow your IP in the firewall (or Azure services if deployed to App Service)
- Serverless databases may need a longer connection timeout on first request

## License

Practice / portfolio project.
