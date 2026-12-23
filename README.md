# Limousine App

A web application for running a limousine company: vehicles, drivers, customers, bookings, contracts, maintenance and payments.

[CodeStencil](https://codestencil.com) generated all the application code from an existing SQL Server database, using its MudBlazor stencil. Nothing in `src` was edited afterwards, so this is exactly what you get. The result is ordinary C#. You can read it, debug it and change it in Visual Studio like any other project, without CodeStencil installed.

![Home page](docs/images/home.png)

![Bookings](docs/images/bookings.png)

## Built with

- ASP.NET Core Web API and Blazor WebAssembly on .NET 9
- [MudBlazor](https://mudblazor.com) for the user interface
- Entity Framework Core with SQL Server
- ASP.NET Core Identity and JWT for signing in
- FluentValidation for checking input

## Run it on your computer

You need the .NET 9 SDK, or a newer SDK with the .NET 9 runtime. You also need SQL Server, and the LocalDB edition that comes with Visual Studio is enough. The commands are for PowerShell and run from the folder you cloned into.

### 1. Create the database

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database/schema.sql
```

This creates a database named `LimousineApp` with empty tables. If you don't have `sqlcmd`, open [database/schema.sql](database/schema.sql) in Visual Studio or SQL Server Management Studio and run it there. SQL Server warns about the key length of three `AspNetUser…` indexes, which you can ignore.

If you want something to look at straight away, add the sample data too:

```powershell
sqlcmd -S "(localdb)\MSSQLLocalDB" -i database/sample-data.sql
```

It adds 100 made-up customers, two drivers, two vehicles, a booking and a few other records. It does not add any user accounts.

### 2. Tell the app where the database is

Create the file `src/Api/appsettings.Local.json`. Git ignores it, so your settings stay on your computer.

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=LimousineApp;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

### 3. Start it

The API and the web client are two programs. Start the API:

```powershell
dotnet run --project src/Api
```

Start the web client in a second terminal:

```powershell
dotnet run --project src/Presentation
```

Open <http://localhost:5137>, choose **Sign up** on the login page and create your account. The name `admin` is reserved, so pick another one. Then sign in.

Every signed-in user can add, change and delete all the records. Only the user accounts are limited to administrators.

The note about `AdminCredentials.txt` on the login page is for whoever generated the application. It doesn't apply to a downloaded copy.

The API documentation is at <http://localhost:5138/swagger>. To try the calls there, run `POST /api/auth/login`, copy the token from the response, choose **Authorize** and paste it.

### 4. Make yourself the administrator

Only administrators can manage users. Add your user name to `src/Api/appsettings.Local.json`, next to `ConnectionStrings`:

```json
"AdminUserName": "your-user-name"
```

Restart the API and sign in again. This works as long as no account is an administrator yet.

## Find your way around the code

| Project | What it contains |
|---|---|
| `src/Core` | Entities and repository interfaces |
| `src/Application` | Services, DTOs, validation rules and mapping |
| `src/Infrastructure` | Database access, repositories and token creation |
| `src/Api` | Controllers, start-up code and settings |
| `src/Presentation` | The Blazor client: pages, dialogs and the calls to the API |
| `src/LimousineApp.AppHost`, `src/LimousineApp.ServiceDefaults` | Optional .NET Aspire host and its shared settings |

Every table follows the same path, so once you know one, you know them all. For bookings:

1. [BookingsPage.razor](src/Presentation/Pages/BookingsPage.razor) shows the list, and [BookingDialog.razor](src/Presentation/Pages/Dialogs/BookingDialog.razor) is the form.
2. [BookingsController.cs](src/Api/Controllers/BookingsController.cs) receives the request.
3. [BookingServiceImplementation.cs](src/Application/Services/Implementation/BookingServiceImplementation.cs) checks it with [BookingDtoValidator.cs](src/Application/Validators/BookingDtoValidator.cs).
4. [BookingRepository.cs](src/Infrastructure/Repositories/BookingRepository.cs) reads and writes the database.

This is the generated search in [ContractRepository.cs](src/Infrastructure/Repositories/ContractRepository.cs):

```csharp
var query = context.Contracts
    .Include(a => a.Customer)
    .AsQueryable();

// Apply Search Filtering
if (!string.IsNullOrWhiteSpace(searchTerm))
{
    var term = searchTerm.Trim();
    query = query.Where(a =>
        a.Name.Contains(term)
        || (a.Description != null && a.Description.Contains(term))
        || a.Customer!.Name.Contains(term));
}
```

## Settings

Put the API settings in `src/Api/appsettings.Local.json`, or set them as environment variables with `__` in place of `:`.

| Setting | Purpose |
|---|---|
| `ConnectionStrings:DefaultConnection` | The SQL Server database. Required |
| `Jwt:Key` | Secret of at least 64 characters that signs the login tokens. Created for you during development, and required everywhere else |
| `Jwt:ExpiryHours` | How long a login lasts. The default is 24 |
| `AdminUserName` | The account that becomes administrator when there is none |
| `Cors:AllowedOrigins` | The addresses the web client may run on. The default is the development addresses |

The web client finds the API through `ApiBaseUrl` in [src/Presentation/wwwroot/appsettings.json](src/Presentation/wwwroot/appsettings.json).

## Run the tests

```powershell
dotnet test tests/LimousineApp.Tests
```

The tests start the real API with an in-memory database, so they need no SQL Server. They cover signing up, signing in, permissions, validation, and searching, sorting and paging. They were written by hand and are not part of the generated code. GitHub runs them on every push.

## Before you put it on the internet

This is a sample, so permissions are kept simple. Decide these first:

- Anyone who can open the app can register.
- Every signed-in user can add, change and delete all data except the user accounts. There are no roles besides administrator.
- The checks cover required fields, text length, ratings from 1 to 5 and valid links between records. Other business rules are up to you. A negative hourly rate is accepted, for example.
- A booking has no date or time, because the original database has none. Add them before you plan real trips with it.
- If two people edit the same record, the last one to save wins, without a warning.

## Licence

[MIT](LICENSE). You can use, change and share this code, including in commercial projects, as long as you keep the copyright notice.
