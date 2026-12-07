# SkillBridge

SkillBridge is an ASP.NET Core MVC platform that connects students with companies offering internship opportunities. Students can build profiles and apply for placements, while companies can publish opportunities and review candidates.

## Features

- Browse, search, filter, and paginate internship listings by keyword, category, city, work arrangement, duration, and application deadline.
- Student registration and sign-in using ASP.NET Core Identity.
- Student profiles with academic details, skills, availability, profile visibility, photo, and PDF CV upload.
- Internship applications with a motivation message, application status tracking, and withdrawal.
- Company profiles and internship listing management.
- Applicant review, application status updates, internal company notes, and controlled CV downloads.
- Company discovery of visible student profiles with filters and contact messaging; students can review and respond to messages.
- Admin dashboards for users, internship moderation, applications, and internship categories.
- Role-based access for students, companies, and administrators.

## Technologies

- C# and ASP.NET Core MVC / Razor Views (.NET 10)
- Entity Framework Core 10 and Microsoft SQL Server
- ASP.NET Core Identity
- Bootstrap 5, Bootstrap Icons, jQuery, and JavaScript

## Project structure

```text
SkillBridge/
├── Controllers/       # MVC controllers for accounts, internships, students, companies, and admin
├── Data/              # EF Core DbContext and database initialization
├── Helpers/           # Shared constants and display helpers
├── Migrations/        # EF Core schema migrations and model snapshot
├── Models/            # Entity and application models
├── Properties/        # Local launch profiles
├── Services/          # Internship, application, file, discovery, and messaging logic
├── ViewModels/        # MVC input and presentation models
├── Views/             # Razor views grouped by feature
├── Storage/CVs/       # Runtime CV storage (ignored by Git)
├── wwwroot/           # Static CSS, JavaScript, libraries, and public images
├── appsettings.json   # Safe shared defaults
└── SkillBridge.csproj
```

There is no solution (`.sln`) file in the repository; open or build `SkillBridge.csproj` directly.

## Prerequisites

- .NET 10 SDK
- Microsoft SQL Server or SQL Server LocalDB
- `dotnet-ef` for running EF Core migration commands manually

## Database configuration and migrations

The committed `appsettings.json` uses SQL Server LocalDB with integrated Windows authentication and contains no database password. To use another SQL Server, set the connection string through the `ConnectionStrings__DefaultConnection` environment variable rather than committing credentials:

```powershell
$env:ConnectionStrings__DefaultConnection = "your-local-or-managed-SQL-Server-connection-string"
```

The application applies pending EF Core migrations during startup. To apply them manually from the project directory:

```powershell
dotnet ef database update --project .\SkillBridge.csproj
```

The migration source files are in `Migrations/` and are included in the repository.

### Optional development sample data

Roles, categories, and skills are initialized without demo credentials. Development demo accounts and their associated sample profiles, internships, and applications are seeded only when all three environment variables below are set. If any are missing, demo seeding is skipped and the application continues starting; no default passwords are used.

- `SKILLBRIDGE_SEED_ADMIN_PASSWORD`
- `SKILLBRIDGE_SEED_COMPANY_PASSWORD`
- `SKILLBRIDGE_SEED_STUDENT_PASSWORD`

For a PowerShell session, enter the values without putting them in shell history:

```powershell
function Set-SeedPassword([string]$Name) {
    $secureValue = Read-Host "Enter a local value for $Name" -AsSecureString
    $pointer = [System.Runtime.InteropServices.Marshal]::SecureStringToBSTR($secureValue)
    try {
        [Environment]::SetEnvironmentVariable(
            $Name,
            [System.Runtime.InteropServices.Marshal]::PtrToStringBSTR($pointer),
            "Process"
        )
    }
    finally {
        [System.Runtime.InteropServices.Marshal]::ZeroFreeBSTR($pointer)
    }
}

Set-SeedPassword "SKILLBRIDGE_SEED_ADMIN_PASSWORD"
Set-SeedPassword "SKILLBRIDGE_SEED_COMPANY_PASSWORD"
Set-SeedPassword "SKILLBRIDGE_SEED_STUDENT_PASSWORD"
```

The seed values must satisfy the password policy configured for ASP.NET Core Identity. They are used only for development sample accounts; do not reuse production credentials.

## Install and run

From the repository directory:

```powershell
dotnet restore .\SkillBridge.csproj
dotnet build .\SkillBridge.csproj
dotnet run --project .\SkillBridge.csproj
```

The launch profiles in `Properties/launchSettings.json` select the Development environment and configure local HTTP/HTTPS URLs. Ensure SQL Server or LocalDB is available and the configured connection string can connect to it. On startup, the app applies migrations and initializes the database.

## Screenshots

Screenshots will be added here. Before publishing screenshots, ensure they do not contain personal information, uploaded documents, or credentials.

## Data and secrets

Local settings, database files, uploaded CVs, avatars, logos, and other runtime uploads are excluded by `.gitignore`. Keep real connection strings and all other credentials in environment variables or another local secret store; do not commit them.
