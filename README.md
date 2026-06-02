# Event Manager

A web application for creating events and managing registrations, built with ASP.NET Core, Razor Pages, EF Core, and SQLite.

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)

## Build

```
dotnet build
```

## Configuration

The application reads its SQLite connection string from `appsettings.Local.json` in the project root. This file is excluded from version control and must be created manually before first run by copying the provided template:

```
copy appsettings.Local.json.template appsettings.Local.json
```

Open `appsettings.Local.json` and adjust the `Data Source` path if needed. A relative path places the database file in the working directory from which the application is started. The database and its schema are created automatically on first start.

## Run

```
dotnet run
```

The application logs its URL to the console once it is ready to serve requests. Open that URL in a browser to use the application.

Logs are also written to daily rolling files under `logs/` in the working directory.

## Provisioning Users

The web application requires a known user account to log in. Accounts are created via the command line — the web UI has no registration or account-management pages.

To create a user:

```
dotnet run -- add-user <username> <password>
```

ASP.NET Core Identity enforces a minimum password complexity (at least 6 characters, including a digit and a non-alphanumeric character). If the supplied password does not meet the requirements, the command prints the validation errors and exits without creating the account.

## Inspecting and Editing the Database

The SQLite database file (default: `event-manager.db`) can be opened directly with the [`sqlite3` CLI](https://www.sqlite.org/cli.html) or any SQLite GUI tool (e.g. [DB Browser for SQLite](https://sqlitebrowser.org/)).

**Open the database:**

```
sqlite3 event-manager.db
```

**Relevant tables:**

| Table | Contents |
|---|---|
| `Events` | All events created through the web application |
| `Registrations` | All registrations, each linked to an event via `EventId` |
| `AspNetUsers` | Known users managed by ASP.NET Core Identity |

**Useful queries:**

```sql
-- List all events
SELECT Id, Name, Location, StartTime, EndTime FROM Events;

-- List all registrations for a specific event
SELECT r.Name, r.PhoneNumber, r.Email
FROM Registrations r
WHERE r.EventId = '<event-id>';

-- List all known users
SELECT UserName FROM AspNetUsers;
```

**Updating data directly:**

```sql
-- Example: correct a typo in an event name
UPDATE Events SET Name = 'Corrected Name' WHERE Id = '<event-id>';
```

Stop the application before making direct writes to the database to avoid conflicts with open EF Core connections.

Type `.quit` to exit the `sqlite3` shell.

## Stop

Press `Ctrl+C` in the terminal where the application is running.
