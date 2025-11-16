# Dynamic Form Builder

An ASP.NET Core MVC solution that lets users compose dynamic dropdown-based forms, store them in SQL Server via stored procedures, and preview saved forms with required field indicators.

## Project Structure

- `DynamicFormBuilder.sln` – Visual Studio 2022 solution containing the MVC app and automated tests.
- `src/DynamicFormBuilder.Web` – ASP.NET Core MVC project with controllers, services, view components, Razor views, and static assets.
- `database/DynamicFormBuilder.sql` – Complete SQL Server script (schema, stored procedures, and seed data).
- `tests/DynamicFormBuilder.Tests` – xUnit project executing integration tests against the live database and service layer.

## Prerequisites

- .NET SDK 8.0 or newer
- SQL Server LocalDB (default with Visual Studio) and the `sqlcmd` CLI
- Windows PowerShell 5+ (default on Windows 10/11)

## Setup & Run

1. **Provision the database** (drops & recreates `DynamicFormBuilderDb` on LocalDB):

   ```powershell
   sqlcmd -S (localdb)\MSSQLLocalDB -i "database/DynamicFormBuilder.sql"
   ```

2. **Restore packages & build the full solution**:

   ```powershell
   dotnet build DynamicFormBuilder.sln
   ```

3. **Run the web app** (launches at https://localhost:5001 by default):

   ```powershell
   cd src/DynamicFormBuilder.Web
   dotnet run
   ```

   - Navigate to `/Forms/Index` for the builder or `/Forms/Manage` for the server-side DataTable grid.

## Automated Tests

Execute the end-to-end tests (these will re-run the SQL script, then validate form creation, dropdown rendering, pagination, and preview data):

```powershell
cd tests/DynamicFormBuilder.Tests
dotnet test
```

## Key Features

- Dynamic dropdown creation with AJAX-based field templates and jQuery validation.
- API layer (`/api/forms`) for form submission, dropdown options, and DataTables server-side pagination.
- View component (`DropdownFieldViewComponent`) powering both builder and preview rendering with required field indicators.
- ADO.NET service layer that interacts exclusively through stored procedures.
- Preview page highlighting selected options and required fields with red asterisks.
- xUnit test suite automating creation, pagination, and dropdown validation scenarios.
