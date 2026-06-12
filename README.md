# Student Management — ASP.NET MVC CRUD

A simple web application to manage a student list, built with ASP.NET MVC and Entity Framework Core.

## Tech Stack

- **Backend:** C#, ASP.NET MVC (.NET)
- **ORM:** Entity Framework Core
- **Database:** SQL Server (running via Docker)
- **Frontend:** Razor Views, Bootstrap

## Features

- View list of students
- Add new student
- Edit student information
- Delete student

## Project Structure

```
StudentManagement/
├── Controllers/
│   └── StudentController.cs
├── Models/
│   └── Student.cs
├── Views/
│   └── Student/
│       ├── Index.cshtml
│       ├── Create.cshtml
│       ├── Edit.cshtml
│       └── Delete.cshtml
├── Data/
│   └── AppDbContext.cs
└── Program.cs
```

## Getting Started

### Prerequisites

- [.NET SDK](https://dotnet.microsoft.com/download)
- [Docker](https://www.docker.com/) (to run SQL Server)

### 1. Run SQL Server with Docker

```bash
docker run -e "ACCEPT_EULA=Y" -e "SA_PASSWORD=YourPassword123" \
  -p 1433:1433 --name sqlserver \
  -d mcr.microsoft.com/mssql/server:2022-latest
```

### 2. Configure Connection String

Update `appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=localhost,1433;Database=StudentDb;User Id=sa;Password=YourPassword123;TrustServerCertificate=True"
}
```

### 3. Apply Migrations

```bash
dotnet ef database update
```

### 4. Run the App

```bash
dotnet run
```

Then open `https://localhost:5001` in your browser.

## Author

**Vo Minh Quan** — [github.com/seants131](https://github.com/seants131)
