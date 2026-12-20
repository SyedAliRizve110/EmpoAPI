# EmpoAPI & JustFlowWeb — Phase-Wise Execution, Migration & Testing Plan

> Master roadmap covering User-Driven Permission Simplification, Attendance IP/GPS + Regularization, Calendar-Aligned Logs, EF Core migrations, and Cross-Tenant verification.

---

## Completed Foundation Snapshot

- [x] **Multi-Tenancy (`EmpoAPI` Phases 1–3):** `TenantEntityBase`, `EmployeeContext` & `MediaContext` global query filters, JWT `"TenantId"` & `"CompanyName"`, `TenantController` (OTP registration, workspace get/update), `IsTenantOwner` protection, scoped directory cache & Cloudinary `{tenantId}/...` prefixes, and explicit `RoleId` / `EmployeeRoleEnum` removal.
- [x] **Multi-Tenancy (`JustFlowWeb` Phase 4):** `/register-company` (2-step email OTP + timezone auto-detect), `/setup` 4-step wizard, `/company-settings`, dynamic `TopBar` company branding, setup reminder banner in `AppShell`, and `UsersTable` `isTenantOwner` sync.
- [x] **Nightly Auto Clock-Out Background Job:** `AutoClockOutJobService` + `NightlyAttendanceCleanupWorker` (`PeriodicTimer` 60m configurable + 10s startup catch-up across active tenants via `TenantEntity.TimeZoneId`).
- [x] **Feed Post Types & Moderator Pinning:** `PostType` (`General`, `Announcement`, `Celebration`), `IsPinned`, `PATCH /api/post/{postId}/pin` (`Post.Moderate`), pin-first feed ordering, and `PostComposer` / `PostCard` emoji & pin UI.

---

## Phase 1 — User-Driven Permissions Consolidation (`EmpoAPI` + `JustFlowWeb`)

**Goal:** Consolidate **~78** endpoint-driven permissions into **19** clear, user-capability-driven permissions across 11 groups with human-readable descriptions, seeded solely from C# code.

### 1A. BuildingBlocks & Permission Constants
- [x] Extend `HasPermissionAttribute`, `PermissionRequirement`, `PermissionPolicyProvider`, and `PermissionAuthorizationHandler` to accept `params string[] permissions` (OR-logic) so controllers use clean `[HasPermission(PermA, PermB)]` instead of manual claim checks.
- [x] Define the **19** canonical permissions:
  - **Post:** `Post.Post`, `Post.Moderate`
  - **Attendance:** `Attendance.Self`, `Attendance.Manage`
  - **Team:** `Team.Manage`
  - **Leave:** `Leave.Self`, `Leave.Manage`
  - **Holiday:** `Holiday.View`, `Holiday.Manage`
  - **Organization:** `Organization.View`, `Organization.Manage`
  - **Employee:** `Employee.Directory`, `Employee.Self`, `Employee.Manage`
  - **Document:** `Document.Self`, `Document.Manage`
  - **Role / User / Tenant:** `Role.Manage`, `User.Manage`, `Tenant.Manage`

### 1B. Seeding, Read-Only Enforcement & Employee Defaults
- [x] Remove `POST /api/permission` (`CreatePermission`) from `PermissionController.cs` so permissions are strictly code-seeded (never created by tenant admins).
- [x] Update `ServiceExtensions.cs` & `DataSeeder.SyncGlobalPermissions` to store plain-English `Description`s, prune obsolete permission rows, and sync all 19 permissions to `"Admin"` roles.
- [x] Update `TenantRepository.DefaultEmployeePermissions` to the **8** self-service defaults (`Post.Post`, `Attendance.Self`, `Leave.Self`, `Holiday.View`, `Organization.View`, `Employee.Directory`, `Employee.Self`, `Document.Self`).
- [x] **Option A on `POST /api/role/list`:** Allow `Role.Manage`, `User.Manage`, or `Employee.Manage` (read-only role dropdown for onboarding employees), while keeping `GET /api/role/{id}`, `POST/PUT /api/role`, and `PUT /api/role/*/permissions` locked to `Role.Manage`.

### 1C. Controllers, Handlers & `JustFlowWeb` Parity
- [x] Update all `EmployeeService` & `MediaService` controllers, `OwnershipGuard`, and handlers to the 19 new permissions (keeping `WorkHistory` create/update restricted to `Employee.Manage`).
- [x] Update `JustFlowWeb` (`permissions.js`, `ownership.js`, `navigation.js`, `router.jsx`, `MobileBottomNav.jsx`, `TopBar.jsx`, `AppShell.jsx`, `LoginPage.jsx`, and all feature components).

---

## Phase 2 — Clock-In / Clock-Out Client IP & GPS Location (`EmpoAPI`)

**Goal:** Capture real caller IP addresses server-side and optional GPS coordinates (`Latitude` / `Longitude`) for both Clock-In and Clock-Out without overwriting Clock-In data.

### Deliverables
- [x] **Server-Side Client IP (`AttendenceController.cs`):**
  - Extract a `ResolveClientIp()` helper reading `X-Forwarded-For` (first IP in chain for Render/proxy), falling back to `X-Real-IP` and `HttpContext.Connection.RemoteIpAddress` (normalizing `::1` / IPv4-mapped IPv6 cleanly).
  - Populate `request.ClockInIP` on `POST /api/attendence/clockIn` and `request.ClockOutIP` on `POST /api/attendence/clockOut` whenever null/whitespace.
- [x] **4 GPS Coordinate Columns (`EmployeeAttendanceEntity`, `EmployeeAttendanceModel`, `ClockInRequest`, `ClockOutRequest`):**
  - Keep `ClockInIP` & `ClockOutIP` and add `double? ClockInLatitude`, `double? ClockInLongitude`, `double? ClockOutLatitude`, `double? ClockOutLongitude` on `EmployeeAttendanceEntity` & `EmployeeAttendanceModel`.
  - Accept optional `Latitude` (`[-90, 90]`) and `Longitude` (`[-180, 180]`) on `ClockInRequest` & `ClockOutRequest` and map them in `ClockInCommandHandler` & `ClockOutCommandHandler`.

---

## Phase 3 — Attendance Regularization Backend (`EmpoAPI`)

**Goal:** Enable employees to request corrections for `Auto Closed`, `Missed Clock-Out`, or missed weekday workdays, and enable Managers / HR / Admin to review and approve/reject them.

### Deliverables
- [x] **Schema & Models:**
  - Create `RegularizationRequestStatus` (`Pending = 0`, `Approved = 1`, `Rejected = 2`) in `Empo.EmployeeService.Application\Enums\`.
  - Create `AttendanceRegularizationEntity : TenantEntityBase` (`EmployeeId`, `AttendanceId?`, `Date`, `RequestedClockInTime`, `RequestedClockOutTime`, `Reason`, `Status`, `ReviewedByUserId?`, `ReviewedAtUtc?`, `RejectionReason?`).
  - Add `DbSet<AttendanceRegularizationEntity> AttendanceRegularization` to `EmployeeContext.cs`.
  - Add `IsRegularized` (`bool`) to `EmployeeAttendanceEntity` & `EmployeeAttendanceModel`, plus regularization metadata fields (`RegularizationRequestId?`, `RegularizationStatus?`, `RegularizationRejectionReason?`, `RequestedClockInTime?`, `RequestedClockOutTime?`).
- [x] **Permissions & Ownership Guard:**
  - **Submit:** `Attendance.Self` / `Attendance.Manage` (self-only unless `Attendance.Manage`).
  - **Pending / Approve / Reject:** `Team.Manage`, `Attendance.Manage`, or `Leave.Manage`.
  - Share an approval helper in `OwnershipGuard.cs` (blocks self-approval; allows `Attendance.Manage` / `Leave.Manage` tenant-wide or `Team.Manage` Dept/Branch managers for direct reportees only).
- [x] **Endpoints (`AttendenceController` — `api/attendence`):**
  - `POST /api/attendence/regularize` — validates `date <= tenantToday`, weekdays only (`Sat`/`Sun` blocked), no approved full-day leave on `date` (half-day leaves allowed), `clockOutTime > clockInTime`, and at most one `Pending` request per `(employeeId, date)` (re-applying after `Rejected` is allowed).
  - `GET /api/attendence/regularize/pending` — returns `Pending` queue scoped to manager's reportees (or entire tenant for `Attendance.Manage` / `Leave.Manage`).
  - `PATCH /api/attendence/regularize/{requestId:guid}/approve` — transactional: updates existing `EmployeeAttendanceEntity` (or creates a new one when `AttendanceId == null`), recalculates `WorkedHours`, sets `Status = InActive`, sets `IsRegularized = true` (preserving `IsAutoClockedOut` as audit history), and marks request `Approved`.
  - `PATCH /api/attendence/regularize/{requestId:guid}/reject` — marks request `Rejected` with `RejectionReason`.
- [x] **Attendance List & Summary Updates (`AttendanceRepository.cs`):**
  - Enrich `POST /api/attendence/list` with latest regularization status/reason per `AttendanceId`, plus `Pending`/`Rejected` missed-day (`AttendanceId == null`) requests when querying an employee's history.
  - Update `GetSummaryAsync` so `missedClockOuts` counts `!s.IsRegularized && (s.IsAutoClockedOut || (s.Date < today && s.Status == AttendanceSessionStatus.Active))`.

---

## Phase 4 — Regularization, GPS Google Maps & Calendar-Aligned Logs UI (`JustFlowWeb`)

**Goal:** Align **My Attendance Logs** to real calendar days, add browser GPS capture + Google Maps links/preview, and wire Employee regularization + Manager/HR approval flows.

### Deliverables
- [x] **Geolocation & API Wiring (`attendance.api.js`, `useAttendanceActions.js`):**
  - Capture optional browser GPS coordinates via `navigator.geolocation.getCurrentPosition(...)` on Clock-In & Clock-Out (gracefully falling back to `null` if denied/unavailable so employees are never blocked from clocking in/out).
  - Send `latitude` and `longitude` inside `clockInApi` and `clockOutApi`.
  - Add `submitRegularizationApi`, `getPendingRegularizationsApi`, `approveRegularizationApi`, `rejectRegularizationApi` in `attendance.api.js` and `queryKeys.attendance.regularizationPending` in `queryKeys.js`.
- [x] **Calendar-Aligned Attendance History & Google Maps Location (`AttendancePage.jsx`, `AttendanceVisualLogs.jsx`, `AttendanceLogsTable.jsx`):**
  - Fetch `getLeaveRequestHistoryApi` (gated on `Leave.Self` / `Leave.Manage`) and `getHolidayListApi` (gated on `Holiday.View` / `Holiday.Manage`) alongside `getAttendanceListApi`.
  - In session Details / expanded view, render **Clock-In & Clock-Out IP** plus **"View on Google Maps"** pin links (`https://www.google.com/maps?q=lat,lng`) and an inline Google Maps preview iframe (`output=embed`, zero API key billing required) whenever coordinates exist.
  - Render every day in `Last 30 Days` / `This Month` / chosen date cleanly:
    - **Logged / Regularized / Pending / Rejected:** Timeline bar, In/Out times, hours, badges (`Completed`, `Active`, `Auto Closed` only when `!isRegularized`, `Regularized`, `Reg. Pending`, `Reg. Rejected` + rejection reason), and inline **Regularize / Re-apply** button.
    - **Approved Leave:** `On Leave` badge + leave type name.
    - **Company Holiday:** `Holiday` badge + holiday name.
    - **Weekend (`Sat`/`Sun`):** Soft muted row + `Weekend` badge.
    - **Past Weekday with no record:** Blank timeline + `No Record` + 1-click **Regularize** button.
  - Add `RegularizeAttendanceModal.jsx` + **"Request Regularization"** button on `AttendancePage.jsx`.
- [x] **Manager / HR Approvals (`MyTeamPage.jsx`, `TeamRegularizationApprovalsList.jsx`):**
  - Add **Attendance Approvals** tab (gated on `Team.Manage`, `Attendance.Manage`, or `Leave.Manage`) with **Approve** and **Reject (with reason)** actions.

---

## Phase 5 — EF Core Migrations & One-Time DB Cleanup (`EmpoAPI` — User Execution)

**Goal:** Generate/apply schema migrations and clear old single-tenant dev rows so the 19 permissions, multi-tenancy, and new attendance columns start clean.

- [x] **Reset Local Dev Data (one-time) & Apply `EmployeeContext` Migration:**
  - Clear old single-tenant data / recreate dev database, then generate & apply migration covering Multi-Tenancy (`Tenant`, `EmailVerificationOtp`, `TenantId`, `User.IsTenantOwner`, nullable `Employee.AddressId`, dropped `EmployeeRole`), Auto Clock-Out (`IsAutoClockedOut`, `AutoClockedOutAtUtc`), Clock-In/Out GPS (`ClockInLatitude`, `ClockInLongitude`, `ClockOutLatitude`, `ClockOutLongitude`), and Regularization (`AttendanceRegularization` table + `EmployeeAttendance.IsRegularized`).
- [x] **Apply `MediaContext` Migration:**
  - Includes Multi-Tenancy (`TenantId` on `Post`, `PostMedia`, `PostLike`, `PostComment`, `EmployeeDocument`, `ProfilePicture`) + `Post.PostType` & `Post.IsPinned`.

---

## Phase 6 — Full End-to-End, Permissions & Cross-Tenant Testing (`EmpoAPI` + `JustFlowWeb`)

### 6A. User-Driven Permissions Verification
- [x] Verify `Permission` table contains only the **19** seeded permissions with clear descriptions (`POST /api/permission` removed), `"Admin"` receives all **19**, and `"Employee"` receives the **8** self-service defaults.
- [x] Verify **HR Onboarding (`Employee.Manage` without `Role.Manage`):** HR can add an employee (`POST /api/role/list` dropdown works) while `GET /api/role/{id}` and `PUT /api/role/*/permissions` remain `403 Forbidden`.
- [x] Verify **Employee vs Manager:** Default Employee can browse Directory, view Org/Holidays, engage on Feed, Clock In/Out, Apply Leave, edit own Profile/Bank/Education/Documents (cannot delete docs or deactivate users); Manager (`+ Team.Manage`) can view My Team board and approve/reject direct reportees' Leaves & Regularizations (cannot self-approve).

### 6B. Multi-Tenant Cross-Tenant Isolation Verification
- [x] **Company Onboarding & Wizard:** Register **Tenant A** and **Tenant B** via `/register-company` (OTP flow + auto timezone), complete `/setup`, verify `TopBar` branding & `/company-settings`.
- [x] **CRUD Isolation:** Confirm Tenant A's JWT receives `404`/`403` when requesting Tenant B's `employeeId`, `leaveRequestId`, `attendance`, `regularizationRequestId`, `postId`, `documentId`, `profile-picture`, `roleId`, or `userId`.
- [x] **Org & Leave Name Isolation:** Confirm Company A and Company B can both create Branch `"HQ"` (`001`), Leave Type `"Annual"`, and Holiday `"2026-12-25"` without collision.
- [x] **Owner & Feed Cache Isolation:** Verify `UsersTable` protects each company's `isTenantOwner`, `MediaService` feed and `InProcessEmployeeDirectoryClient` (`user-summary:{tenantId}:{userId}`) only return same-tenant authors, and Cloudinary uploads land in `{tenantId}/...`.

### 6C. Attendance, Auto Clock-Out, IP, GPS Location, Regularization & Feed Verification
- [ ] **Clock-In / Clock-Out IP & GPS Location:** Clock in and out with browser location allowed -> verify 4 GPS coords + IP save without Clock-Out overwriting Clock-In, and Google Maps link/preview works. Test with location blocked -> Clock-In still succeeds (`null` lat/lng, valid IP saved).
- [ ] **Nightly Auto Clock-Out:** Backdate an `Active` row across two tenants with different `TimeZoneId`s -> boot `Empo.ApiGateway` -> confirm startup catch-up closes stale rows (`IsAutoClockedOut = true`, `WorkedHours = 0`, `ClockOutDevice = "System (Auto)"`, `MISSED OUT = 1`).
- [ ] **Calendar View & Regularization Lifecycle:** Verify `Weekend`, `Holiday`, `On Leave`, and blank past weekdays render properly; submit regularization (blocked on weekends & full-day leaves, max 1 `Pending` per day) -> reject with reason -> re-apply -> approve -> confirm `WorkedHours` updates, `IsRegularized = true`, `IsAutoClockedOut` stays `true` in DB, and `MISSED OUT` drops to `0`.
- [ ] **Media Feed:** Create `General`, `Announcement` (`📢`), and `Celebration` (`🎉`) posts; verify `Post.Moderate` can Pin/Unpin (`PATCH /api/post/{postId}/pin`) and pinned post stays on top of Page 1 while regular users (`Post.Post`) don't see Pin.

---

## Phase 7 — Portfolio Hardening, Automated Tests & Recruiter Polish (`EmpoAPI` + `JustFlowWeb`)

**Goal:** Push the project from a strong feature build (~7/10 mid-level, ~8/10 junior) to an interview-ready **8.5–9/10** portfolio project by adding targeted automated tests, fixing backend consistency/hygiene gaps, and polishing presentation.

### 7A. Automated Tests (`Empo.Tests` — xUnit)
- [ ] Add an xUnit test project covering the highest-value business & security rules (15–20 focused tests):
  - **Cross-Tenant Isolation:** Verify `EmployeeContext` & `MediaContext` global query filters never leak Tenant B rows under Tenant A's context.
  - **`OwnershipGuard`:** Self-only enforcement, blocking self-approval (even for Admin), `Team.Manage` scoped to managed Department/Branch only, and `Attendance.Manage`/`Leave.Manage` tenant-wide review.
  - **Attendance Regularization (`SubmitRegularizationCommandHandler`):** Weekend block, future-date block, pre-joining-date block (`DateOfJoining ?? DateCreated`), approved full-day leave block (half-day allowed), duplicate `Pending` conflict (`409`), re-apply after `Rejected`, and UTC time validation.
  - **Nightly Auto Clock-Out (`AutoClockOutJobService`):** Closes stale `Active` sessions per tenant timezone with `IsAutoClockedOut = true`, `WorkedHours = 0`, `ClockOutDevice = "System (Auto)"`, leaving current-day sessions open.

### 7B. Backend Hygiene, Consistency & Security Hardening
- [ ] **Tenant-Local Today in `ClockIn` / `ClockOut`:** Replace `DateTime.Today` in `ClockInCommandHandler` & `ClockOutCommandHandler` with `AutoClockOutJobService.ResolveTenantLocalDate(...)` so live clock-in/out matches `Regularization` & `AutoClockOut`.
- [ ] **Security & Build Warnings:** Upgrade/resolve `NU1902`/`NU1903` vulnerable package warnings (`Microsoft.Bcl.Cryptography`, `Microsoft.Extensions.Identity.Core`, `Microsoft.AspNetCore.Mvc.Core`) and trim avoidable nullable/obsolete compiler warnings.
- [ ] **Rate Limiting:** Add ASP.NET Core rate limiting on anonymous OTP/login endpoints (`/api/tenant/register/request-otp`, `/api/tenant/register`, login, forgot-password).
- [ ] **CI Workflow (GitHub Actions):** Add `.github/workflows/ci.yml` running `dotnet build`, `dotnet test`, and `npm run build` (`JustFlowWeb`) on push/PR.

### 7C. Recruiter-Ready Presentation
- [x] **Create `README.md` (`EmpoAPI` & `JustFlowWeb`):** Architecture diagram (modular monolith + multi-tenancy), 19-permission RBAC summary, setup/deploy instructions, live URLs, and PWA notes.
- [ ] **Populate Demo Data & Add README Screenshots** *(blur/mask personal email & exact home GPS coordinates before committing!)*:
  - **`JustFlowWeb/docs/screenshots/`:** `desktop-home.png` (feed + pinned post + right rail), `desktop-attendance.png` (calendar logs + expanded IP & Google Maps preview), `desktop-setup.png` (Wizard Step 3 or Step 4 Roles & Permissions), `mobile-home.png` (installed PWA home screen).
  - **`EmpoAPI/docs/screenshots/`:** `swagger.png` (grouped Swagger endpoints), `roles-matrix.png` (optional 19-permission matrix drawer).
  - Uncomment screenshot blocks in both `README.md` files once added, and add safe demo login instructions if desired.
- [ ] **Cleanup Check:** Remove unused legacy single-service `Startup.cs` artifacts if no longer deployed separately (and document any kept route names like `/api/attendence` for backwards compatibility).
