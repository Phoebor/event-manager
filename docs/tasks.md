# Task List

Tasks are ordered by dependency. Each task lists its blockers under "Depends on".

---

## T-01: Project setup
**Status:** Complete

Create the ASP.NET Core web application project with Razor Pages, EF Core, SQLite, and ASP.NET Core Identity packages referenced.
- Configure `appsettings.json` (log level: info, SQLite connection string placeholder)
- Create `appsettings.Local.json` (actual SQLite file path, excluded from version control)
- Configure basic logging to file via built-in `ILogger` (ADR-09)
- Add Bootstrap via the default Razor Pages layout

**Depends on:** —

---

## T-02: Data models
**Status:** Complete

Define entity classes matching the data model in the design:
- `Event`: Id (Guid), Name, Description, Location, StartTime (UTC), EndTime (UTC)
- `Registration`: Id (Guid), EventId (FK), Name, PhoneNumber, Email

Apply Data Annotations for all validation constraints (mandatory fields, max lengths, E.164 phone, HTML5 email pattern) per ADR-06.

**Depends on:** T-01

---

## T-03: Database context and Identity setup
**Status:** Complete

- Create `AppDbContext` with `DbSet<Event>` and `DbSet<Registration>`, inheriting from `IdentityDbContext`
- Register Identity (cookie auth, default UI suppressed) and EF Core with SQLite in `Program.cs`
- Call `EnsureCreated()` on startup for the application tables; let Identity handle its own schema (ADR-03)
- Configure cascade delete: deleting an Event removes its Registrations

**Depends on:** T-02

---

## T-04: User provisioning CLI (UC-06)
**Status:** Complete

Add a CLI command (e.g. `dotnet run -- add-user <username> <password>`) to create a known user via ASP.NET Core Identity:
- Show usage if no arguments are provided
- Show a validation error for invalid/incomplete arguments
- Hash and persist the user on valid input
- Log the action at info level

**Depends on:** T-03

---

## T-05: Login page (UC-01)
**Status:** Complete

Implement `/Account/Login` Razor Page:
- Form with username and password fields
- Validate credentials via `SignInManager`; show a generic error on failure
- Redirect to the originally requested URL after successful login, or to UC-03 if accessed directly

**Depends on:** T-03

---

## T-06: Event list page (UC-03)
**Status:** Complete

Implement `/Events` Razor Page:
- Read and display all events (name, location, start time, end time) localized to the browser's time zone
- Link each event to UC-04 (`/Events/{id}`)
- Show "Create event" button only when the user is logged in (links to UC-02)
- Log the read action at info level

**Depends on:** T-03, T-05

---

## T-07: Event detail page (UC-04)
**Status:** Complete

Implement `/Events/{id}` Razor Page:
- Show all event fields, localized to the browser's time zone
- Show a not-found error with a link to UC-03 if the event does not exist
- Show the list of registrations (all fields) only when the user is logged in
- Show a "Register" button linking to UC-05 (`/Events/{id}/Register`)
- Log the read action at info level

**Depends on:** T-06

---

## T-08: Create event page (UC-02)
**Status:** Complete

Implement `/Events/Create` Razor Page:
- Require authentication; redirect to UC-01 if not logged in
- Form for all event fields; accept times in the user's local time zone, convert to UTC before persisting
- Start time defaults to the current date and time; end time defaults to current date and time plus one hour (both in local time)
- Server-side validation via Model Binding and Data Annotations; show field-level errors on failure
- On success, redirect to UC-04 for the new event and log the creation at info level

**Depends on:** T-07

---

## T-09: Create registration page (UC-05)
**Status:** Complete

Implement `/Events/{id}/Register` Razor Page:
- Show a not-found error with a link to UC-03 if the event does not exist
- Form for all registration fields (name mandatory; phone and email optional, each validated per spec)
- Server-side validation; show field-level errors on failure
- On success, persist the registration linked to the event, redirect to UC-04, and log the creation at info level

**Depends on:** T-07

---

## T-10: Navigation menu (UC-07 + UC-01 update)
**Status:** Complete

Update `Pages/Shared/_Layout.cshtml` to satisfy UC-07 and the new UC-01 step:
- Remove the "Home" and "Privacy" links; the menu contains only the items listed in UC-07
- Add a "Create Event" link in the navbar pointing to `/Events/Create` (visible to all users; anonymous users are redirected to login by the existing page guard)
- Add a conditional auth section in the navbar:
  - When the user is anonymous: show a "Login" link pointing to `/Account/Login`
  - When the user is authenticated: show the logged-in username as plain text (non-interactive)

**Depends on:** T-05

---

## T-11: Logout (UC-08)
**Status:** Complete

Implement logout (UC-08):
- Add a `POST /Account/Logout` Razor Page handler that calls `SignOutAsync` and redirects to UC-03
- Update `Pages/Shared/_Layout.cshtml`: replace the plain-text username with the username plus a "Logout" button (POST form) when the user is authenticated
- Log the logout action at info level

**Depends on:** T-10

---

## T-12: README (operational documentation)
**Status:** Complete

Write `README.md` covering:
- Prerequisites and how to build
- How to run the application
- How to provision known users (referencing UC-06 / T-04)
- Where the SQLite database file is located

**Depends on:** T-04, T-11 (all features complete)

---
