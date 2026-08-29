# HRMManagement (Controller-based MVC)

A server-rendered version of the HR Management System using the standard ASP.NET Core MVC pattern — Controllers + Views — rather than Razor Pages.

- **Stack:** ASP.NET Core 10 MVC + Entity Framework Core + SQL Server + Bootstrap 5
- One project, no separate frontend/API split. Controllers handle requests and return Views.

## Project Structure

```
HRMManagement-MVC/
├── backend/
│   ├── HRMManagement.sln
│   └── HRMManagementWeb/
│       ├── Controllers/
│       │   ├── HomeController.cs       <- Dashboard (route: / or /Home/Index)
│       │   └── EmployeesController.cs  <- Index/Create/Edit/Delete actions
│       ├── Views/
│       │   ├── Shared/_Layout.cshtml   <- sidebar + nav shell, used by every view
│       │   ├── Home/Index.cshtml       <- Dashboard view
│       │   └── Employees/
│       │       ├── Index.cshtml        <- list + search + delete
│       │       ├── Create.cshtml       <- add form
│       │       └── Edit.cshtml         <- edit form
│       ├── Models/Employee.cs
│       ├── Data/AppDbContext.cs
│       ├── Program.cs
│       └── appsettings.json
├── database/schema.sql
└── README.md
```

## Prerequisites

- Visual Studio 2026 with the **ASP.NET and web development** workload
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- SQL Server (LocalDB, Express, Developer, or Docker)

## Run It

Open `backend/HRMManagement.sln` in Visual Studio 2026 and press **F5** — uses LocalDB by default, no separate setup needed if the ASP.NET workload is installed.

Or from the command line:

```bash
cd backend/HRMManagementWeb
dotnet restore
dotnet ef migrations add InitialCreate   # first time only
dotnet run
```

Then open the URL shown in your terminal (e.g. `https://localhost:5021`). The database and sample employees are created automatically on first run.

## Controller-based MVC vs. Razor Pages

This project uses the **classic MVC pattern**:

- **Routing** goes through `Program.cs`'s conventional route (`{controller=Home}/{action=Index}/{id?}`), not per-file routing like Razor Pages.
- **`HomeController`** and **`EmployeesController`** each expose actions (`Index`, `Create`, `Edit`, `Delete`) that return `View()` results.
- **Views** live under `Views/<ControllerName>/<ActionName>.cshtml` — e.g. `Views/Employees/Index.cshtml` is rendered by `EmployeesController.Index()`.
- Forms post back using `asp-action`/`asp-controller` tag helpers, and model binding + validation (`[Required]`, `[EmailAddress]`, etc. on `Employee.cs`) work the same way as in the Razor Pages version.
- Delete uses a Bootstrap modal per row, posted via `EmployeesController.Delete(int id, string? search)`.

## Adding a New Page

1. Add an action method to an existing controller, or create a new controller under `Controllers/` (copy `EmployeesController.cs` as a template).
2. Create a matching view under `Views/<ControllerName>/<ActionName>.cshtml`.
3. Add a nav entry in `Views/Shared/_Layout.cshtml`'s sidebar `<ul>` (copy one of the existing `<li>` blocks, updating `asp-controller`/`asp-action`, icon, and label).

No central route file to edit for new controllers — the default route pattern in `Program.cs` picks up any `{Controller}/{Action}` combination automatically.

## Adding a New Entity

Follow the existing `Employee` pattern for any new entity (e.g. `Department`, `LeaveRequest`):
1. Add a model in `Models/`.
2. Register the `DbSet<T>` in `Data/AppDbContext.cs`.
3. Add a controller in `Controllers/` with `Index`/`Create`/`Edit`/`Delete` actions (copy `EmployeesController.cs`).
4. Add matching views under `Views/<Entity>/` (copy the `Employees` view folder and adjust field names).
5. Run `dotnet ef migrations add <Name>` to generate the schema change.

## Notes

- Bootstrap 5 and Bootstrap Icons are loaded via CDN in `_Layout.cshtml` — no npm install required.
- `database/schema.sql` is provided as an alternative to EF Core migrations if you prefer setting up the database manually.
# HRMManagementMVC
