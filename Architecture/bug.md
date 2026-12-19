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



