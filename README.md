# EmpoAPI

Multi-tenant HRMS backend powering **[JustFlowWeb](https://github.com/SyedAliRizve110/JustFlowWeb)** — built with **.NET 10**, **PostgreSQL**, **EF Core**, and **MediatR** as a modular monolith behind a single API gateway.

- **Live API:** https://empo-api.onrender.com/health
- **Swagger UI:** https://empo-api.onrender.com/swagger
- **Frontend App:** https://just-flow-pink.vercel.app

> **Note:** Hosted on Render's free tier, so the first request after ~15 minutes of inactivity can take 30–50 seconds to wake up.

---

## Why I built this

Most HRMS sample projects stop at basic employee CRUD. I wanted to work through the real edge cases a multi-company SaaS backend runs into: strict tenant data isolation, simple role-based permissions a non-technical admin can actually understand, timezone-aware background jobs, and attendance correction workflows with audit trails.

---

## Architecture

Both services share a single deployable host (`Empo.ApiGateway`) for simple, low-cost hosting while keeping domain code, DbContexts, and PostgreSQL schemas cleanly separated.

```mermaid
flowchart LR
  Web["JustFlowWeb (React / Vercel)"] --> GW["Empo.ApiGateway (.NET 10 / Render)"]
  subgraph Modules["Modular Monolith"]
    Emp["EmployeeService\n(employee schema)"]
    Med["MediaService\n(media schema)"]
    BB["BuildingBlocks\n(Auth, Exceptions, Base Entities)"]
  end
  GW --> Emp
  GW --> Med
  Emp --> BB
  Med --> BB
  Emp --> DB[("PostgreSQL (Neon)")]
  Med --> DB
  Med --> Cloud["Cloudinary\n({tenantId}/...)"]
  Emp --> Brevo["Brevo HTTPS API\n(OTP & Welcome Emails)"]
```

### Solution Layout

```text
Empo.ApiGateway                  # Single runtime host, Swagger aggregation, CORS, /health
Empo.EmloyeeService.Api          # Auth, Tenant, Employee, Attendance, Leave, Holiday, Org, RBAC
Empo.EmployeeService.Application # CQRS commands/queries (MediatR), guards, DTOs
Empo.EmployeeService.Domain      # Domain layer
Empo.EmployeeService.Infrastructure # EmployeeContext, EF migrations, repositories, background jobs, Brevo email
Empo.MediaService.Api            # Posts, Likes, Comments, Documents, Profile Pictures
Empo.MediaService.Application    # Media CQRS handlers & models
Empo.MediaService.Infrastructure # MediaContext, EF migrations, Cloudinary integration
Empo.BuildingBlocks.*            # Shared TenantEntityBase, Permission auth handler, exceptions
```

*(Note: `Empo.EmloyeeService.Api` and `/api/attendence` keep their original names for backwards compatibility with existing deployments and clients.)*

---

## Key Engineering Highlights

### Multi-Tenancy
- Every tenant-scoped table inherits `TenantEntityBase` and is filtered automatically via EF Core global query filters on both `EmployeeContext` and `MediaContext`.
- Two-step company onboarding with email OTP verification (`POST /api/tenant/register/request-otp` → `POST /api/tenant/register`), creating a workspace, default `Admin` / `Employee` roles, and protected owner account (`IsTenantOwner = true`).
- Tenant-isolated caching (`user-summary:{tenantId}:{userId}`) for in-process author lookups from `MediaService` and tenant-prefixed Cloudinary folders (`{tenantId}/...`).

### User-Driven RBAC (19 Permissions)
Instead of forcing company admins to juggle ~78 endpoint-level checkboxes, permissions are grouped into **19 capability-based permissions** seeded strictly from code (`DataSeeder` syncs `"Admin"` roles and prunes obsolete rows; admins cannot create arbitrary permission keys):

- **Post:** `Post.Post`, `Post.Moderate`
- **Attendance:** `Attendance.Self`, `Attendance.Manage`
- **Team:** `Team.Manage`
- **Leave:** `Leave.Self`, `Leave.Manage`
- **Holiday:** `Holiday.View`, `Holiday.Manage`
- **Organization:** `Organization.View`, `Organization.Manage`
- **Employee:** `Employee.Directory`, `Employee.Self`, `Employee.Manage`
- **Document:** `Document.Self`, `Document.Manage`
- **Workspace / Access:** `Role.Manage`, `User.Manage`, `Tenant.Manage`

New tenants automatically start with 8 self-service defaults on the `Employee` role. `HasPermission` supports OR-logic (`[HasPermission(PermA, PermB)]`) and pairs with `OwnershipGuard` to block self-approval and scope managers strictly to their managed departments/branches.

### Attendance, Auto Clock-Out & Regularization
- **Server-side IP + optional GPS coordinates:** `AttendenceController` resolves real proxy IPs (`X-Forwarded-For` / `X-Real-IP`) and stores separate Clock-In and Clock-Out latitude/longitude pairs without overwriting Clock-In data.
- **Nightly Auto Clock-Out (`BackgroundService`):** `NightlyAttendanceCleanupWorker` runs on startup catch-up and then on a configurable `PeriodicTimer` interval across active tenants using each tenant's `TimeZoneId`. Stale `Active` sessions are closed with `WorkedHours = 0`, `IsAutoClockedOut = true`, and `ClockOutDevice = "System (Auto)"`.
- **Attendance Regularization:** Employees can request fixes for auto-closed sessions or missed weekdays (no weekends, future dates, pre-joining dates before `DateOfJoining ?? DateCreated`, approved full-day leaves, or duplicate `Pending` requests). Approvals run inside a DB transaction, recalculate worked hours, set `IsRegularized = true`, and preserve `IsAutoClockedOut` as audit history.
- **Merged Calendar List:** `POST /api/attendence/list` enriches real sessions with latest regularization metadata and merges missed-day `Pending`/`Rejected` requests into the same response so the client doesn't need an extra endpoint.

### Email Delivery on Free-Tier Cloud Hosts
- `NotificationService` supports **Brevo's HTTPS REST API** (`https://api.brevo.com/v3/smtp/email` over port `443`) when `Notifications:Brevo:ApiKey` is set — avoiding SMTP port blocks on hosts like Render — and falls back to MailKit SMTP for local development.
- Branded HTML templates live in `Empo.EmployeeService.Infrastructure/Data/EmailTemplate/` (OTP verification, workspace welcome, employee login credentials, password reset).

---

## Tech Stack

- **Runtime:** .NET 10, ASP.NET Core Web API
- **Database:** PostgreSQL (Neon in production), Entity Framework Core 9 (`Npgsql`)
- **Patterns:** CQRS with MediatR, Repository Pattern, AutoMapper, Global Exception Middleware
- **Auth:** JWT Bearer + Refresh Token rotation, custom permission policy provider
- **Integrations:** Cloudinary (media/document storage), Brevo (transactional email), Telegram Bot API (SMS/alerts hook)
- **Hosting:** Docker on Render (API) + Neon (PostgreSQL)

---

## Running Locally

### Prerequisites
- [.NET 10 SDK](https://dotnet.microsoft.com/download)
- PostgreSQL 15+
- Cloudinary account (for uploads) and Brevo account (for OTP/welcome emails)

### 1. Clone the repo
```bash
git clone https://github.com/SyedAliRizve110/EmpoAPI.git
cd EmpoAPI
```

### 2. Configure local settings
Create `Empo.ApiGateway/appsettings.Development.json` (gitignored) or use .NET User Secrets:

```json
{
  "ConnectionStrings": {
    "EmployeeConnection": "Host=localhost;Port=5432;Database=Empo;Username=postgres;Password=YOUR_PASSWORD",
    "MediaConnection": "Host=localhost;Port=5432;Database=Empo;Username=postgres;Password=YOUR_PASSWORD",
    "DefaultConnection": "Host=localhost;Port=5432;Database=Empo;Username=postgres;Password=YOUR_PASSWORD"
  },
  "Jwt": {
    "Key": "YOUR_32_PLUS_CHAR_SECRET_KEY",
    "Issuer": "EmpoAPI",
    "Audience": "JustFlowWeb"
  },
  "Cloudinary": {
    "CloudName": "YOUR_CLOUD_NAME",
    "ApiKey": "YOUR_API_KEY",
    "ApiSecret": "YOUR_API_SECRET"
  },
  "Notifications": {
    "Brevo": {
      "ApiKey": "YOUR_BREVO_API_KEY",
      "FromEmail": "verified-sender@yourdomain.com",
      "FromName": "JustFlow"
    }
  }
}
```

### 3. Run the API Gateway
On startup (`Database:MigrateOnStartup = true` by default), both `EmployeeContext` and `MediaContext` migrations are applied and the 19 permissions are seeded automatically.

```bash
dotnet run --project Empo.ApiGateway
```

Local URLs:
- **Swagger UI:** `https://localhost:7194/swagger` (or `http://localhost:5026/swagger`)
- **Health check:** `http://localhost:5026/health`

### Creating EF Core Migrations
`Microsoft.EntityFrameworkCore.Design` is referenced in the individual service API projects:

```powershell
# EmployeeContext
dotnet ef migrations add <MigrationName> `
  --context EmployeeContext `
  --project Empo.EmployeeService.Infrastructure `
  --startup-project Empo.EmloyeeService.Api

# MediaContext
dotnet ef migrations add <MigrationName> `
  --context MediaContext `
  --project Empo.MediaService.Infrastructure `
  --startup-project Empo.MediaService.Api
```

---

## Deploying with Docker (Render / Railway)

- **Build context:** repo root (`.`)
- **Dockerfile:** `Empo.ApiGateway/Dockerfile`
- **Health check path:** `/health`

Required environment variables (use `__` instead of `:` on Linux hosts):
- `ASPNETCORE_ENVIRONMENT=Production`
- `ConnectionStrings__EmployeeConnection`, `ConnectionStrings__MediaConnection`, `ConnectionStrings__DefaultConnection` *(Npgsql format: `Host=...;Port=5432;Database=...;Username=...;Password=...;SSL Mode=Require;Trust Server Certificate=true`)*
- `Jwt__Key`, `Jwt__Issuer`, `Jwt__Audience`
- `Cloudinary__CloudName`, `Cloudinary__ApiKey`, `Cloudinary__ApiSecret`
- `Notifications__Brevo__ApiKey`, `Notifications__Brevo__FromEmail`, `Notifications__Brevo__FromName`
- `Cors__AllowedOrigins__0=https://just-flow-pink.vercel.app`
- `Database__MigrateOnStartup=true`
- `Swagger__Enabled=true` *(optional)*
- `Jobs__AutoClockOutIntervalMinutes=60`

---

## Main API Groups

| Group | Base Route | Highlights |
|---|---|---|
| Auth | `/api/auth` | Login, refresh token rotation, change/forgot password |
| Tenant | `/api/tenant` | OTP workspace registration, current tenant get/update |
| Employees | `/api/employee` | Onboarding (auto-provisions user + credentials email), list, details, status, celebrations |
| Profile Data | `/api/bank`, `/api/education`, `/api/employee-work-history` | Self-service & HR-managed employee records |
| Attendance | `/api/attendence` | Clock-in/out (IP + GPS), today, summary, calendar list, team board, regularization |
| Leaves & Holidays | `/api/leave-type`, `/api/leave-balance`, `/api/leave-request`, `/api/holiday` | Day calculation, apply/cancel, manager approval, balance initialization |
| Organization | `/api/branch`, `/api/department`, `/api/designation` | Company structure & manager assignment |
| RBAC | `/api/role`, `/api/permission`, `/api/user` | Code-seeded permissions, role permission matrix, user status |
| Media & Docs | `/api/post`, `/api/employee/{employeeId}/document`, `/api/employee/{employeeId}/profile-picture` | Feed posts (`General`/`Announcement`/`Celebration`), pinning, likes, comments, employee docs |

---

## Screenshots

### Swagger API Documentation (Employee & Media Services)
![Swagger API Groups](docs/screenshots/swagger.png)

### User-Driven RBAC (19 Code-Seeded Permissions)
![Roles & Permissions Matrix](docs/screenshots/roles-matrix.png)

### Attendance Tracking (Server IP, GPS Coordinates & Regularization)
![Attendance Logs & Google Maps](docs/screenshots/desktop-attendance.png)

### Home Feed & Live Session Timer
![Home Feed](docs/screenshots/desktop-home.png)

*See all desktop & mobile PWA screenshots in [JustFlowWeb](https://github.com/SyedAliRizve110/JustFlowWeb#screenshots) or try the live API docs at [empo-api.onrender.com/swagger](https://empo-api.onrender.com/swagger).*

---

## Roadmap

- Automated xUnit test suite (`OwnershipGuard`, cross-tenant query filters, regularization rules, auto clock-out)
- Tenant-local date consistency in live `ClockIn` / `ClockOut`
- Rate limiting on OTP and auth endpoints
- GitHub Actions CI (`dotnet build`, `dotnet test`, frontend build)
