# Known Bugs & Fixes Tracker

## BUG-001 — Regularize Option Shown for Dates Before Employee/User Was Created
- **Status:** Fixed (requires EF migration for `Employee.DateOfJoining`)
- **Area:** `EmpoAPI` (`SubmitRegularizationCommandHandler` / `RegularizationRepository`) + `JustFlowWeb` (`AttendancePage.jsx`, `AttendanceVisualLogs.jsx`, `RegularizeAttendanceModal.jsx`)
- **Severity:** Medium

### Symptom
When a brand-new user (e.g., **Demo Admin** created on **19 Dec 2026**) opens **Attendance → Attendance Logs**, past weekdays prior to account creation (`18 Dec`, `17 Dec`, `16 Dec`, `15 Dec`, `14 Dec`, …) display **`No Record`** with an active **`Regularize`** action. Submitting a regularization request for those dates is also not blocked by the backend.

### Root Cause
1. `AttendanceVisualLogs.jsx` builds every calendar day inside the selected range (`30d` / `month`) and enables **`Regularize`** for any past weekday (`dateKey < today`) with no attendance/leave/holiday record — without checking the employee's start/creation date.
2. `SubmitRegularizationCommandHandler.cs` validates `date <= tenantToday`, weekdays only, approved full-day leave, and pending duplicates — but does not check `date >= employeeCreatedDate`.
3. `EmployeeEntity` has no `DateOfJoining` column yet; both `EmployeeEntity` and `UserEntity` inherit `DateCreated` from `EntityBase`.

### Proposed Fix
Add **`DateOnly? DateOfJoining`** (or `JoiningDate`) to **`EmployeeEntity`** (with fallback to `EmployeeEntity.DateCreated` in tenant local timezone when null):

1. **Backend (`EmpoAPI` — requires small EF migration):**
   - Add `public DateOnly? DateOfJoining { get; set; }` to `EmployeeEntity` (and map it in Employee DTOs / Create & Update Employee forms so HR can set it).
   - Set default `DateOfJoining` to tenant local today when registering a company owner or creating an employee without an explicit joining date.
   - In `RegularizationValidationContext` / `RegularizationRepository.GetRegularizationValidationContextAsync`, return `DateOnly? EmployeeStartDate` using `employee.DateOfJoining ?? AutoClockOutJobService.ResolveTenantLocalDate(employee.DateCreated, tenantTimeZoneId)`.
   - In `SubmitRegularizationCommandHandler`, reject with `400 Bad Request` when `request.Date < validation.EmployeeStartDate` (`"Cannot regularize attendance before your joining date."`).
   - Expose `dateOfJoining` on the employee/profile response so the UI can read it without a new endpoint.
2. **Frontend (`JustFlowWeb`):**
   - Add optional **Joining Date** input in **Create / Edit Employee** drawer (`Employee.Manage`).
   - Pass `employeeStartDate` (`dateOfJoining || dateCreated`) into `AttendanceVisualLogs.jsx` and `RegularizeAttendanceModal.jsx`.
   - For calendar dates where `dateKey < employeeStartDate`:
     - Stop showing **`No Record` + `Regularize`** (either omit empty rows before `employeeStartDate` or show muted `Not Joined`).
   - In `RegularizeAttendanceModal.jsx`, set `min={employeeStartDate}` on the date input and validate `date >= employeeStartDate`.

---

## BUG-002 — Incomplete Workspace Setup Does Not Redirect to `/setup` on Login
- **Status:** Fixed
- **Area:** `JustFlowWeb` (`LoginPage.jsx` / `AppShell.jsx` / `router.jsx`)
- **Severity:** Medium

### Symptom
When a newly registered company's setup is still incomplete (`isSetupCompleted === false`), logging in lands on `/` (**Home**) showing only a top reminder banner (`Complete Workspace Setup →`) instead of taking the admin directly to `/setup`.

### Proposed Fix
- On login (and in `AppShell` / route guard), if `tenant.isSetupCompleted === false` **and** the user holds `Tenant.Manage`, redirect straight to `/setup` until setup is finished (non-admin employees stay unaffected).

---

## ENH-001 — Workspace Setup Wizard: "Skip for Now" in Company Holidays
- **Status:** Fixed
- **Area:** `JustFlowWeb` (`CompanySetupWizardPage.jsx` — Step 3: `3. Leave & Holidays`)

### Fix
- Add a **"Skip for now"** button inside the **Company Holidays** section / Step 3 so admins can proceed without initializing/adding holidays right away.

---

## ENH-002 — Workspace Setup Wizard: Add Roles & Permissions Step Before Invite Team
- **Status:** Fixed
- **Area:** `JustFlowWeb` (`CompanySetupWizardPage.jsx`)

### Fix
- Insert a new **Roles & Permissions** step **between** `3. Leave & Holidays` and `Invite Team & Finish` (5 steps total):
  1. `Company Profile`
  2. `Org Structure`
  3. `Leave & Holidays` *(with Skip for now)*
  4. **`Roles & Permissions`** *(create new roles with permissions, or edit default `Employee` role permissions)*
  5. `Invite Team & Finish`

---

## UI-001 — Overly Technical Copy in Role Permissions Drawer
- **Status:** Fixed
- **Area:** `JustFlowWeb` (Roles & Access → Permissions Drawer)

### Symptom
The drawer shows developer-oriented wording that confuses non-technical admins:
- Subtitle: `"Pre-hydrated from current role assignments. Saves atomically."`
- Info banner: `"Updated permissions take effect for affected users on their next token refresh or login."`

### Proposed Fix
Replace with simple, user-friendly copy:
- Subtitle: `"Choose what users with this role can access."`
- Info banner: `"Permission changes apply the next time affected users sign out and sign back in."`

---

## UI-002 — Plain/Unstyled Company Workspace Welcome Email
- **Status:** Fixed
- **Area:** `EmpoAPI` (`RegisterTenantCommandHandler` / Notification Email Templates)

### Symptom
The `"Welcome to {CompanyName} on JustFlow"` email is sent as plain two-line text (`Hi {FirstName}, Your company workspace {CompanyName} has been created.`), which does not match the styled HTML layout of the other JustFlow emails (e.g., employee welcome / OTP / password reset templates).

### Proposed Fix
- Create/reuse the shared branded JustFlow HTML email template (header, card layout, primary CTA button to sign in / complete setup, next-steps checklist, footer) for tenant registration welcome email.

---

## ENH-003 — Full Employee Attendance Page / Tab for Managers & HR
- **Status:** Open
- **Area:** `EmpoAPI` (`AttendanceListQueryHandler`, `GetAttendanceSummaryQueryHandler`, `AttendenceController`) + `JustFlowWeb` (`EmployeeProfilePage.jsx` or dedicated `/attendance/:employeeId` page, `TeamTodayBoard.jsx`, `MyTeamPage.jsx`)

### Requirement
Managers (`Team.Manage` — direct reportees only) and Admin/HR (`Attendance.Manage` — tenant-wide) need a full page showing an employee's complete attendance details (same view the employee sees: monthly summary bar, calendar-aligned logs, worked hours, IP addresses, Google Maps pin link + inline map toggle, and regularization status/reason).

### Proposed Fix
1. **Backend (`EmpoAPI`):** Allow `Team.Manage` on `POST /api/attendence/list` and `GET /api/attendence/{employeeId}/summary` strictly for direct reportees in managed Department/Branch (keep `Attendance.Manage` tenant-wide).
2. **Frontend (`JustFlowWeb`):** Add a full employee attendance view (dedicated page `/team/attendance/:employeeId` or `Attendance` tab on `EmployeeProfilePage.jsx`) reusing `AttendanceSummaryBar` + `AttendanceVisualLogs` (read-only), linked from **My Team → Today's Status** and **Team Roster**.

---

## ENH-004 — Read-Only Coworker Public Profile API & Page
- **Status:** Open
- **Area:** `EmpoAPI` (`EmployeeController`, `EmployeeRepository`) + `JustFlowWeb` (`EmployeeProfilePage.jsx`, `DirectoryPage.jsx`)

### Requirement
Employees with `Employee.Directory` should be able to view a coworker's non-sensitive profile details:
- **Included:** Photo, Name, Email, Date of Birth, Education, Work History, Designation, Department, Branch.
- **Excluded (stays private):** Bank details, home address, phone number, documents.

### Proposed Fix
1. **Backend (`EmpoAPI`):** Add `GET /api/employee/{id}/public` (`[HasPermission(Permissions.EmployeeDirectory, Permissions.EmployeeManage)]`) returning only the safe fields above.
2. **Frontend (`JustFlowWeb`):** When a user without `Employee.Manage` opens `/employees/:id` (or clicks a coworker in Directory / Search), render the read-only public profile view.

---

## BUG-003 — Case-Sensitive Search Across All List Endpoints (PostgreSQL `LIKE` vs `ILIKE`)
- **Status:** Open
- **Area:** `EmpoAPI` (all repositories using `EF.Functions.Like`)
- **Severity:** Medium

### Symptom
Searching `"ali"` does not return `"Ali"` because PostgreSQL's `LIKE` (`EF.Functions.Like`) is **case-sensitive** (unlike SQL Server).

### Affected Files (40 occurrences across 12 repositories)
`AttendanceRepository`, `BranchRepository`, `DepartmentRepository`, `DesignationRepository`, `EmployeeRepository`, `PermissionRepository`, `RoleRepository`, `UserRepository`, `HolidayRepository`, `LeaveBalanceRepository`, `LeaveRequestRepository`, `LeaveTypeRepository`.

### Proposed Fix
Replace `EF.Functions.Like(...)` with **`EF.Functions.ILike(...)`** (PostgreSQL case-insensitive search) in every affected repository.

---

## ENH-005 — Display & Assign Department, Branch, Designation on Employee Profile (`Employee.Manage`)
- **Status:** Open
- **Area:** `EmpoAPI` (`EmployeeModel`, `UpdateEmployeeCommandHandler`, `EmployeeRepository.UpdateEmployee`) + `JustFlowWeb` (`OverviewTab.jsx`)

### Requirement
- Show **Designation**, **Department**, and **Branch** on every employee's profile details (read-only for employees).
- Allow **HR / Admin (`Employee.Manage`)** to assign/update **Designation**, **Department**, and **Branch** directly from the employee profile (`OverviewTab`).

### Proposed Fix
1. **Backend (`EmpoAPI`):** Add optional `DepartmentId`, `BranchId`, `DesignationId` to `EmployeeModel` and update them in `EmployeeRepository.UpdateEmployee` **only** when caller holds `Employee.Manage` (ignore if self-editing without `Employee.Manage`).
2. **Frontend (`JustFlowWeb`):** Display `Department`, `Branch`, and `Designation` in `OverviewTab.jsx` for all viewers; render dropdown selectors when editing with `Employee.Manage`.

---

## ENH-006 — Show Live In / Out Presence Status (Don't Confuse with Account Active)
- **Status:** Open
- **Area:** `EmpoAPI` (`EmployeeListModel`, `EmployeeRepository`) + `JustFlowWeb` (`DirectoryPage.jsx`, `ProfileHeaderCard.jsx`)

### Requirement
The current **`Active` / `Inactive`** badge means account enabled/disabled, which looks like "online / clocked in". Show employees' actual **today's presence** (`In` / `Out` / `On Leave` — without exposing private IP/GPS/hours) in **Directory** and **Employee Profile**, and make the account status label unmistakable when shown (e.g. `Deactivated` only when disabled, or `Account Active`).







