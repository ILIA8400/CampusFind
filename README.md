# CampusFind

A university Lost and Found management system built with **ASP.NET Core MVC and .NET 10**. CampusFind helps students and university staff report lost or found belongings, browse published reports, and submit ownership claims. Administrators review reports and claims and coordinate the return process.

The application currently provides a **Persian, right-to-left (RTL) interface**, including Jalali dates, Persian numerals, and the Vazirmatn font.

[![.NET 10](https://img.shields.io/badge/.NET-10-512BD4)](https://dotnet.microsoft.com/)
[![ASP.NET Core MVC](https://img.shields.io/badge/ASP.NET%20Core-MVC-blue)](https://learn.microsoft.com/aspnet/core/)
[![SQL Server](https://img.shields.io/badge/Database-SQL%20Server-red)](https://www.microsoft.com/sql-server)
[![Entity Framework Core](https://img.shields.io/badge/ORM-EF%20Core%2010-68217A)](https://learn.microsoft.com/ef/core/)
[![License: MIT](https://img.shields.io/badge/License-MIT-green)](LICENSE)

## Table of Contents

- [Features](#features)
- [Screenshots](#screenshots)
- [Technology Stack](#technology-stack)
- [Architecture and Project Structure](#architecture-and-project-structure)
- [Prerequisites](#prerequisites)
- [Getting Started](#getting-started)
  - [SQL Server](#option-1-sql-server-default)
  - [SQLite Demo Mode](#option-2-sqlite-demo-mode)
  - [Demo Accounts](#demo-accounts)
- [Acceptance Scenarios](#acceptance-scenarios)
- [Business Rules](#business-rules)
- [Roles and Permissions](#roles-and-permissions)
- [Testing](#testing)
- [Security](#security-notes)
- [Troubleshooting](#troubleshooting)
- [License](#license)

## Features

### For students

- **Lost and found reports:** Submit a report with a title, description, category, location, date, and image.
- **Browse and search:** Search and filter published reports by text, type, category, and location, with server-side sorting and pagination.
- **Ownership claims:** Submit a claim for a found item and provide information that helps demonstrate ownership.
- **In-app notifications:** Receive updates about report moderation, claim decisions, and item handovers.
- **Personal dashboard:** View report and claim statistics, report statuses, and recent notifications.

### For administrators

- **Administration dashboard:** Review system activity and item statistics, including charts powered by Chart.js.
- **Report moderation:** Approve or reject submitted reports. Pending reports are visible only to their owner and administrators.
- **Claim review:** Approve or reject ownership claims with an administrative note. Approving one claim automatically rejects other pending claims for the same item.
- **Category management:** Create, edit, and delete categories. A category cannot be deleted while it is associated with items.
- **User management:** Search users, activate or deactivate accounts, and manage roles.
- **Item handover:** Mark an item as returned after it has been handed over to its verified claimant.

### User experience and technical features

- Persian RTL interface built with Bootstrap 5 RTL and the Vazirmatn font.
- Jalali date display and Persian numeral formatting throughout the application.
- A custom Jalali date selector with Persian month names and correct month lengths.
- Three-layer architecture separating Core, Infrastructure, and Web concerns.
- Entity Framework Core 10 with a Code First approach.
- ASP.NET Core Identity with Student and Admin roles and localized validation messages.
- Image upload validation for JPG, JPEG, PNG, and WEBP files (up to 5 MB), including file-signature checks.
- Automatic anti-forgery validation for unsafe form requests.
- Idempotent demo-data seeding.
- Optional file-backed SQLite demo mode for trying the application without installing SQL Server.

## Screenshots

The following screenshots are captured from the running application.

| Home page | Browse items |
|:---:|:---:|
| ![Home page](docs/screenshots/home.png) | ![Browse items](docs/screenshots/browse.png) |

| Item details | Ownership claim form |
|:---:|:---:|
| ![Item details](docs/screenshots/item-details.png) | ![Ownership claim form](docs/screenshots/claim-form.png) |

| Student dashboard | Submit a report |
|:---:|:---:|
| ![Student dashboard](docs/screenshots/dashboard.png) | ![Submit a report](docs/screenshots/report-item.png) |

| Login | Registration |
|:---:|:---:|
| ![Login page](docs/screenshots/login.png) | ![Registration page](docs/screenshots/register.png) |

| Admin dashboard | Admin item management |
|:---:|:---:|
| ![Admin dashboard](docs/screenshots/admin-dashboard.png) | ![Admin item management](docs/screenshots/admin-items.png) |

| Claim review | Category management |
|:---:|:---:|
| ![Claim review](docs/screenshots/admin-claim-details.png) | ![Category management](docs/screenshots/admin-categories.png) |

| User management | Notifications |
|:---:|:---:|
| ![User management](docs/screenshots/admin-users.png) | ![Notifications](docs/screenshots/notifications.png) |

## Technology Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core MVC on .NET 10 |
| Language | C# |
| Database | SQL Server (default), SQLite (demo mode) |
| ORM | Entity Framework Core 10 — Code First |
| Authentication and authorization | ASP.NET Core Identity |
| Views | Razor Views |
| Front end | Bootstrap 5 RTL, Bootstrap Icons, jQuery |
| Validation | jQuery Validation and server-side validation |
| Charts | Chart.js 4 |
| Date handling | .NET PersianCalendar |
| Font | Vazirmatn |

## Architecture and Project Structure

CampusFind is organized into three projects:

- **Core:** Domain entities, enums, service contracts, result models, and business rules. It does not depend on the Infrastructure layer.
- **Infrastructure:** Entity Framework Core persistence, migrations, Identity configuration, data seeding, and service implementations.
- **Web:** ASP.NET Core MVC application, controllers, Razor views, view models, admin area, static assets, and UI helpers.

```text
CampusFind/
├── CampusFind.sln
├── README.md
├── LICENSE
├── docs/
│   └── screenshots/
├── scripts/
│   └── smoke-test.sh
├── CampusFind.Core/
│   ├── Entities/
│   ├── Enums/
│   ├── Interfaces/
│   └── Models/
├── CampusFind.Infrastructure/
│   ├── Data/
│   ├── Identity/
│   └── Services/
└── CampusFind.Web/
    ├── Areas/
    │   └── Admin/
    ├── Controllers/
    ├── Helpers/
    ├── ViewModels/
    ├── Views/
    └── wwwroot/
```

## Prerequisites

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0)
- One of the following database options:
  - **SQL Server** (LocalDB, Express, or a full SQL Server installation) for the default configuration.
  - **SQLite demo mode** if you want to run the application without SQL Server.
- An internet connection for the frontend CDN resources (Bootstrap, Vazirmatn, jQuery, and Chart.js).

## Getting Started

### Option 1: SQL Server (default)

Clone the repository, restore dependencies, and run the web project:

```bash
git clone https://github.com/ILIA8400/CampusFind.git
cd CampusFind
dotnet restore
dotnet run --project CampusFind.Web
```

The application will print its local URL in the terminal (typically an address using port `5xxx`).

If you are not using LocalDB, update the `DefaultConnection` connection string in `CampusFind.Web/appsettings.json`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=.;Database=CampusFindDb;Trusted_Connection=True;TrustServerCertificate=True;MultipleActiveResultSets=true"
  }
}
```

On startup, the application applies the SQL Server migrations and seeds the demo data.

### Option 2: SQLite demo mode

SQLite demo mode lets you run the application without installing SQL Server. The database is file-backed; it is not an in-memory database.

**Linux / macOS**

```bash
Database__UseSqliteDemoMode=true dotnet run --project CampusFind.Web
```

**Windows PowerShell**

```powershell
$env:Database__UseSqliteDemoMode="true"
dotnet run --project CampusFind.Web
```

You can also set `Database:UseSqliteDemoMode` to `true` in `appsettings.json`.

> **Note:** The included migrations target SQL Server. In SQLite demo mode, the database schema is created using `EnsureCreated`. Use SQL Server and the migration workflow for a production deployment.

### Demo Accounts

The application seeds demo data on startup. Seeding is idempotent, so running the application multiple times does not create duplicate seed records.

| Role | Email | Password |
|---|---|---|
| Admin | `admin@campusfind.local` | `Admin@12345` |
| Student | `john@campusfind.local` | `Student@12345` |
| Student | `sarah@campusfind.local` | `Student@12345` |
| Student | `alex@campusfind.local` | `Student@12345` |
| Student | `emma@campusfind.local` | `Student@12345` |
| Student | `david@campusfind.local` | `Student@12345` |

The sample dataset includes 6 users, 9 categories, 18 items, 6 claims, and notifications. Items cover different workflow states so you can explore the application without creating all records yourself.

> **Security warning:** These are public demo credentials intended only for local evaluation. Change or remove them before deploying the application to any shared or production environment. Never reuse these passwords.

## Acceptance Scenarios

The project documents 12 end-to-end acceptance scenarios. According to the project's test notes, these scenarios are also covered by the automated smoke-test script, which performs 88 checks.

| # | Scenario |
|---:|---|
| 1 | Visitors can view the home page, live statistics, and recently published items. Pending reports are not shown publicly. |
| 2 | Visitors can browse, search, filter, sort, and paginate published items. |
| 3 | Published item details are public. Pending or closed items are hidden from visitors; the report owner and administrators can view pending reports privately. |
| 4 | New students can register with unique student numbers and email addresses. Duplicate values are rejected with localized validation messages. |
| 5 | Invalid login attempts show localized errors; accounts are locked after five failed attempts, and deactivated users cannot sign in. |
| 6 | A student can submit a lost or found report. New reports remain pending and are visible to their owner in the personal dashboard. |
| 7 | Students can edit or delete only their own pending or rejected reports. Attempts to modify another user's report are denied. |
| 8 | When an administrator approves a report, it becomes publicly visible and the reporter receives a notification. |
| 9 | When an administrator rejects a report, the reporter receives a notification and can edit and resubmit it. |
| 10 | Students can claim published found items belonging to other users. Duplicate claims, claims on lost items, and claims on their own reports are blocked. |
| 11 | When an administrator approves a claim, the item becomes claimed, other pending claims for that item are rejected, and relevant users are notified. |
| 12 | An administrator can mark an item as returned. The claimant and finder receive notifications. Categories associated with items cannot be deleted, and deactivated users cannot sign in. |

## Business Rules

### Item lifecycle

```text
Pending Review
    ├── Admin approves ──> Published
    │                         ├── Claim approved ──> Claimed ──> Returned
    │                         └── Admin closes ───> Closed
    └── Admin rejects ───> Rejected
```

- Every new report starts in **Pending Review**.
- Only published items are visible to the public.
- Students can edit or delete only their own reports while those reports are pending or rejected. Administrators can manage reports regardless of their status.
- Closed items are excluded from public browsing.
- Pending reports can be viewed only by their owner and administrators.

### Ownership claim rules

- Claims can be submitted only for **published found items** belonging to another user.
- A user can have only one active claim (pending or approved) for a given item.
- Approving a claim changes the item status to **Claimed** and automatically rejects all other pending claims for that item within the same transaction.
- Rejecting a claim requires an administrator's note.
- After the physical handover, an administrator marks the item as **Returned**.

### Other rules

- A category cannot be deleted while it is associated with an item.
- An administrator cannot change their own account status or role.
- Uploaded images must be JPG, JPEG, PNG, or WEBP and no larger than 5 MB. File names are randomized and file signatures are checked.

## Roles and Permissions

| Capability | Visitor | Student | Admin |
|---|:---:|:---:|:---:|
| View the home page, browse items, and view published item details | Yes | Yes | Yes |
| Search, filter, sort, and paginate items | Yes | Yes | Yes |
| Register and sign in | Yes | Yes | Yes |
| Create, edit, and delete item reports | No | Yes* | Yes |
| Submit ownership claims | No | Yes* | No |
| Personal dashboard, notifications, and profile | No | Yes | Yes |
| Approve, reject, or close reports | No | No | Yes |
| Review claims and record item handovers | No | No | Yes |
| Manage categories and users | No | No | Yes |

`*` Student actions are subject to the business rules described above.

## Testing

### Automated smoke tests

The `scripts/smoke-test.sh` script exercises the main application workflows using `curl` in SQLite demo mode.

Start the application in one terminal:

```bash
cd CampusFind
Database__UseSqliteDemoMode=true dotnet run --project CampusFind.Web --urls http://127.0.0.1:5099
```

Then, from another terminal, run:

```bash
bash scripts/smoke-test.sh
```

The documented expected result is:

```text
RESULTS: 88 passed, 0 failed
```

The checks cover the acceptance scenarios, business-rule enforcement, authorization, anti-forgery validation, Persian/RTL rendering, the Jalali date selector, private previews of unpublished reports, category CRUD, and image uploads.

### Build

Build the solution with:

```bash
dotnet build CampusFind.sln
```

The project notes report a clean build with no errors or warnings. Build results may vary depending on your local SDK and environment.

## Security Notes

- **Anti-forgery protection:** Global `AutoValidateAntiforgeryTokenAttribute` validation is applied to unsafe MVC requests.
- **Authentication:** ASP.NET Core Identity uses secure authentication cookies and account lockout after five failed login attempts (10-minute lockout).
- **Authorization:** Administrative pages require the Admin role. Ownership and business-rule checks are enforced in services, not only in the UI.
- **Image uploads:** File extensions, content types, and file signatures are checked. Files receive GUID-based names.
- **Server-side validation:** Business rules are enforced by application services; client-side validation is an additional usability layer.
- **Password policy:** Passwords require at least 8 characters, including uppercase and lowercase letters, a digit, and a special character.

For security issues, please use the repository's GitHub issue tracker for non-sensitive reports. Do not publish details of an exploitable vulnerability in a public issue.

## Troubleshooting

| Problem | Suggested solution |
|---|---|
| SQL Server connection fails on startup | Check `ConnectionStrings:DefaultConnection` in `CampusFind.Web/appsettings.json`, or use SQLite demo mode. |
| Persian fonts or icons do not load | Check your internet connection; frontend assets are loaded from CDNs. |
| A report date is rejected as being in the future | Check your system clock and enter the date using the Jalali date selector. |
| EF Core model changes are not reflected | SQL Server migrations are applied at startup. In SQLite demo mode, delete the local `CampusFindDemo.db` file and restart to recreate the demo database. |
| Identity error messages appear in English | Identity errors are localized through `PersianIdentityErrorDescriber`. If you find an untranslated message, please open an issue. |

## License

CampusFind is released under the [MIT License](LICENSE).

---

Built with care for university communities.
