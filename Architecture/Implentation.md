# EmpoAPI — Two-Part Backend Implementation & Bug-Fix Plan

> **Architecture Contract:** Every change below MUST strictly obey [architecture.md](file:///c:/Users/aliri/source/repos/EmpoAPI/Architecture/architecture.md) (Clean Architecture + MediatR CQRS; **all** validation and `AppException` throws belong in **Handlers only**; **Repositories** expose pure EF queries, updates, and `Is...` helper primitives; register every `I*Service` → `*Repository` in `DependencyInjection.cs`; add permissions to [EmployeePermissions.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.BuildingBlocks.Infrastructure/Configuration/Auth/EmployeePermissions.cs) or [Permissions.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/Authorization/Permissions.cs)).
>
> **Topology Decision:** **Two microservices permanently** (`Empo.EmloyeeService.Api` + `Empo.MediaService.Api`). `Empo.ApiGateway` will **not** be implemented.
>
> **Frontend Sync Pairing:** See `JustFlowWeb/Docs/ImplementationPlan.md` (`v2.0.0`). **Part 1** unlocks Frontend Phase 1–2 start (`Task 1.2+`); **Part 2 (Track 2A & Track 2B)** runs concurrently alongside UI development and lands at Sync Checkpoints 1 & 2.

---

## Execution Overview

| Track | Timing | Why It Exists | Consumed By JustFlow |
| :--- | :--- | :--- | :--- |
| **Part 1 — Pre-UI Blockers** | **Finish BEFORE UI Task 1.2 starts** | Prevents auth identity gaps, data corruption on profile edits, negative leave balances, broken `CreatePost` user IDs, and attendance permission leaks in Phase 1–2. | Unlocks `JustFlowWeb` **Phases 1 & 2** cleanly on Day 1. |
| **Part 2 · Track 2A** | **Concurrent with UI Phases 1–2** | Keka Home & Team APIs, `MediaService` Service Discovery author hydration + Edit/Comment-Delete, Attendance range/date/KPI filters, `EmployeeModel` org enrichment & status toggle, Org CRUD bug fixes. | **Sync Checkpoint 1** (`Tasks 2.6–2.7`) -> Unlocks **Phase 3**. |
| **Part 2 · Track 2B** | **Concurrent with UI Phase 3** | RBAC permission readback & atomic sync, Admin User Directory (`list`/`status`), Role repo bug fixes, uniform pagination across Org/LeaveType/RBAC lists, Holiday column cleanup, Swagger attribute fixes. | **Sync Checkpoint 2** (`Tasks 3.4–3.5`) -> Unlocks **Phase 4**. |

---

## PART 1 — Critical / High-Priority Pre-UI Blockers (Must Land Before Frontend Starts)

Frontend UI work (`JustFlowWeb` **Task 1.2+**) stays paused until these 6 items are verified:

### P1.1. Enrich `LoginResponse` with `FullName` & `Email`
- **Problem:** [LoginResponse.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/AuthService/Login/LoginResponse.cs) omits `FullName` and `Email`, forcing an extra `GET /api/employee/{employeeId}` round-trip on login (which fails for employees lacking `Employee.Get`).
- **What It Does & Implementation:**
  - Add `public string FullName { get; set; } = string.Empty;` and `public string Email { get; set; } = string.Empty;` to [LoginResponse.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/AuthService/Login/LoginResponse.cs).
  - In [UserRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/AuthRepository/UserRepository.cs) (`GetRefreshTokenAsync`), add `.ThenInclude(u => u.Employee)` alongside `.ThenInclude(u => u.Role)`. (`GetByEmailAsync` already includes `Employee`).
  - Populate `Email = user.Email` and `FullName = string.IsNullOrWhiteSpace($"{user.Employee?.FirstName} {user.Employee?.LastName}".Trim()) ? user.UserName : $"{user.Employee?.FirstName} {user.Employee?.LastName}".Trim()` in both [LoginCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/AuthService/Login/LoginCommandHandler.cs) and [RefreshTokenCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/AuthService/RefreshToken/RefreshTokenCommandHandler.cs).

### P1.2. Fix `EmployeeRepository.UpdateEmployee` Bug & Add `Employee.ManageAny`
- **Problems Found in Audit:**
  1. [EmployeeRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/EmployeeRepository.cs) (`UpdateEmployee`): queries `FirstOrDefaultAsync` *tracked* (without `AsNoTracking()`), then maps `EmployeeModel` to a new `EmployeeEntity` and calls `_dbSet.Update(...)` — risking an EF tracking key collision **and** overwriting `DepartmentId`, `BranchId`, and `DesignationId` back to `null` (because `EmployeeModel` does not carry them).
  2. `GET /api/employee/{employeeId}` and `PUT /api/employee` check `[HasPermission(Permissions.EmployeeGet/Update)]` without `OwnershipGuard`, meaning regular employees either cannot open their own "My Profile" Overview tab or would gain permission to view every coworker's PII.
- **Implementation:**
  - Add `public const string EmployeeManageAny = "Employee.ManageAny";` to [EmployeePermissions.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.BuildingBlocks.Infrastructure/Configuration/Auth/EmployeePermissions.cs).
  - Guard [GetEmployeeDetailsQueryHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Employees/GetEmployeeDetails/GetEmployeeDetailsQueryHandler.cs) and [UpdateEmployeeCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Employees/UpdateEmployee/UpdateEmployeeCommandHandler.cs) with `OwnershipGuard.EnsureSelfOrPermission(_userContext, employeeId, EmployeePermissions.EmployeeManageAny)`.
  - Fix `EmployeeRepository.UpdateEmployee` to mutate the tracked `employeeEntity` directly (updating `FirstName`, `LastName`, `Email`, `DateOfBirth`, `EmployeeRole`, `IsActive`, `Address`, `Phone`) while preserving `DepartmentId`, `BranchId`, `DesignationId`, `CreatedBy`, and `DateCreated`.

### P1.3. Add `GET /api/attendence/{employeeId:guid}/today` & `Attendance.ManageAny`
- **Problems Found in Audit:**
  - Home Dashboard needs a single-call endpoint to hydrate today's Clock-In/Out card without needing org-wide `Attendence.List` permission.
  - `POST /api/attendence/list` currently allows any caller with `Attendence.List` to query `employeeId: null` or another coworker's logs with zero `OwnershipGuard`.
- **Endpoints & Rules:**
  - **New Endpoint:** `GET api/attendence/{employeeId:guid}/today` (`[HasPermission(Permissions.AttendenceClockIn)]`, `OwnershipGuard.EnsureSelfOrPermission(_userContext, employeeId, EmployeePermissions.AttendanceManageAny)`): returns today's active `EmployeeAttendanceModel?` (or most recent completed shift for `DateOnly.FromDateTime(DateTime.Today)`, or `null` / `200 OK` when not clocked in yet).
  - **Fix `POST api/attendence/list`:** Add `public const string AttendanceManageAny = "Attendance.ManageAny";` to [EmployeePermissions.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.BuildingBlocks.Infrastructure/Configuration/Auth/EmployeePermissions.cs) and enforce in [AttendanceListQueryHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Attendence/AttendenceList/AttendanceListQueryHandler.cs): if `!_userContext.HasPermission(EmployeePermissions.AttendanceManageAny)`, ensure `request.employeeId == currentEmployeeId` (`ForbiddenException` otherwise).

### P1.4. Fix Leave Approval Over-Allocation & Cancellation Integrity Bugs
- **Problems Found in Audit:**
  1. Two non-overlapping `Pending` leave requests can both pass `ApplyLeaveRequestCommandHandler` (since `Apply` checks `balance.Available` individually, ignoring other `Pending` requests), and [ApproveLeaveRequestCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Leaves/LeaveRequest/ApproveLeaveRequest/ApproveLeaveRequestCommandHandler.cs) approves without re-checking available balance — allowing `balance.Available` to go negative.
  2. [LeaveRequestRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/LeaveRepository/LeaveRequestRepository.cs) (`ApproveAsync` / `CancelAsync`) deducts/refunds using only `StartDate.Year`, misaccounting leaves spanning Dec 31 -> Jan 1.
  3. [CancelLeaveRequestCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Leaves/LeaveRequest/CancelLeaveRequest/CancelLeaveRequestCommandHandler.cs) allows cancelling an `Approved` leave after `StartDate` has already passed, refunding `Used` days retroactively.
- **Implementation:**
  - Expose leave request summary (`LeaveTypeId`, `LeaveType.IsPaid`, `StartDate`, `EndDate`, `NumberOfDays`, `Status`) in `LeaveApprovalContext` (or a repository read helper). In `ApproveLeaveRequestCommandHandler`, re-check paid leave `balance.Available >= numberOfDays` before calling `ApproveAsync` (`400 BadRequestException` if insufficient).
  - In `ApplyLeaveRequestCommandHandler`, reject cross-year ranges (`StartDate.Year != EndDate.Year`) with a clear `BadRequestException` prompting separate year requests.
  - In `CancelLeaveRequestCommandHandler`, if existing status is `Approved` and `StartDate.Date < DateTime.UtcNow.Date` without `EmployeePermissions.LeaveRequestManageAny`, throw `BadRequestException("Cannot cancel an approved leave that has already started.")`.

### P1.5. Fix `MediaService` `CreatePost` `UserId` & 0-Byte HTTP Status
- **Problems Found in Audit:**
  - [MediaService.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.MediaService.Infrastructure/Data/Services/MediaService.cs) line 106 comments out `UserId`, causing `POST /api/post` to return `00000000-0000-0000-0000-000000000000` (so post owners cannot immediately see Delete on freshly created posts).
  - Line 127 throws `BadHttpRequestException` for `0`-byte files, which `GlobalExceptionMiddleware` turns into `500 INTERNAL_SERVER_ERROR` instead of `400`.
- **Implementation:**
  - Set `UserId = post.UserId` in `CreatePostAsync`.
  - Throw `new BadRequestException("Upload file cannot be empty (0 bytes).")` in `ValidateMediaFile`.

### P1.6. Move Temporary Cleanup Endpoint Out of `api/user`
- **Problem:** `DELETE api/user/{userId:guid}` in [UserController.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/Controllers/UserController.cs) currently hard-deletes linked non-Admin `EmployeeEntity` rows as a dev test helper for email reuse.
- **Implementation:**
  - Move this helper to `Controllers/TestController.cs` under `[Route("api/test")]` (`DELETE api/test/user/{userId:guid}`), guarded with `#if DEBUG` / Development environment check, and remove `UserDelete` / `DELETE /api/user` from production RBAC/UI docs.

---

## PART 2 — Non-Blocking Concurrent Backend Track (Does Not Hinder Frontend Start)

These items develop simultaneously with `JustFlowWeb` UI phases and sync cleanly at **Checkpoint 1** (Track 2A) and **Checkpoint 2** (Track 2B).

---

### Track 2A — Parallel With UI Phases 1–2 (Synced Before UI Phase 3)

#### 2A.1. `MediaService` Author Hydration via Service Discovery + Edit/Comment Delete
- **Problem:** `PostedByName` and `CommentedByName` are currently blank (`""`) across `CreatePost`, `GetFeed`, `AddComment`, and `GetComments` because user profiles live in `EmployeeService`.
- **Batch Service Discovery Endpoint (`EmployeeService`):**
  - `POST api/employee/user-summaries` (`[Authorize]`): accepts `{ userIds: Guid[] }` and returns `List<UserSummaryModel>` (`{ userId, employeeId, fullName, email }`) in one EF query — prevents N+1 HTTP calls per feed page.
- **Consul Discovery Client (`MediaService`):**
  - Register `IEmployeeDirectoryClient` (`HttpClient` + `IMemoryCache` with 10-minute sliding/absolute expiration per `userId`) using **Consul** service discovery (`Consul:Host:Port`) with a static `EmployeeService:BaseUrl` (`https://localhost:7208`) config fallback when Consul isn't running locally.
  - Hydrate `PostedByName` & `CommentedByName` cleanly in `CreatePostAsync`, `GetFeedAsync`, `AddCommentAsync`, and `GetCommentsAsync`.
- **Remaining Feed Endpoints *(from previous P2)*:**
  - `PUT api/post/{postId:guid}` (`MediaPermissions.PostCreate`, author only): edit post text/caption; throws `NotFoundException` or `ForbiddenException`.
  - `DELETE api/post/{postId:guid}/comment/{commentId:guid}` (`MediaPermissions.PostComment` or `PostModerate`): soft-deletes comment (`IsDeleted = true`) if caller is comment author or holds `Post.Moderate`.

#### 2A.2. Attendance Active-Employee Date Fix, Range Filters & Keka Team Endpoints
- **`POST api/attendence/active-employee` Date & Org Filters Fix:**
  - Currently returns `Status == AttendanceSessionStatus.Active` across **all historical dates** (yesterday's forgotten clock-out appears as "Active Today") and ignores pagination.
  - Extend `ActiveEmployeeListRequest` (`ModelFilterBase`) with: `DateOnly? Date` *(handler/repo defaults to `DateOnly.FromDateTime(DateTime.Today)`)*, `Guid? DepartmentId`, `Guid? BranchId`, `bool IncludeUnclosedPriorDays = false`. Return `{ employeeId, name, departmentName, branchName, date, clockInTime, status }` with SQL `.Skip()/.Take()`.
- **`POST api/attendence/list` Range Filters & Pagination:**
  - Extend `AttendanceListRequest` to inherit `ModelFilterBase` + add `DateOnly? FromDate`, `DateOnly? ToDate`, `AttendanceSessionStatus? Status`, `Guid? DepartmentId`, `Guid? BranchId`, and apply SQL `.Skip()/.Take()` (`OrderByDescending(Date)`). *(Preserves existing `{ employeeId, date }` callers safely.)*
- **`GET api/attendence/{employeeId:guid}/summary` *(Keka UI API — Attendance KPI Cards)*:**
  - Query: `?year=2026&month=12` (`HasPermission(Attendence.List)` or `Attendence.ClockIn`, guarded with `OwnershipGuard.EnsureSelfOrPermission(..., EmployeePermissions.AttendanceManageAny)`).
  - Returns `{ year, month, workingDaysInMonth, presentDays, totalWorkedHours, avgHoursPerDay, missedClockOuts, approvedLeaveDays, holidayCount }` for Keka's monthly attendance header cards.
- **`GET api/attendence/team/{managerId:guid}` *(Keka UI API — My Team Live Status Board)*:**
  - Query: `?date=YYYY-MM-DD` (defaults today; guarded by `LeaveRequest.Manager` / `Attendence.List` + `OwnershipGuard.EnsureSelfOrPermission(..., EmployeePermissions.AttendanceManageAny)`).
  - Lists reportees under departments/branches managed by `managerId`, combining today's attendance session + approved leaves + holidays into a single Keka "My Team Today" status: `{ employeeId, fullName, designationName, departmentName, status: "ClockedIn" | "Completed" | "NotClockedIn" | "OnLeave" | "Holiday" | "Weekend", clockInTime?, clockOutTime?, workedHours? }`.

#### 2A.3. Employee Enrichment, Offboarding, Team Roster & Keka Home Widgets
- **Enrich `EmployeeModel` *(previously P1)*:**
  - Add `DepartmentId`, `DepartmentName`, `BranchId`, `BranchName`, `DesignationId`, `DesignationName` to `GetEmployeeDetails` & `EmployeeListAsync`.
  - Add optional `DepartmentId`, `BranchId`, `DesignationId`, `IsActive` filters + SQL `.Skip()/.Take()` pagination to `GetEmployeeListRequest` / `EmployeeRepository`.
- **`PATCH api/employee/{employeeId:guid}/status` (`Permissions.EmployeeUpdate`) *(previously P1)*:**
  - Body: `{ isActive: bool }`. Activates or deactivates an employee; when deactivating (`false`), cascades `UserEntity.IsActive = false` and revokes active refresh tokens so offboarded staff cannot keep calling APIs.
- **`GET api/employee/manager/{managerId:guid}` (`Permissions.EmployeeList` / `Employee.ManageAny`) *(previously P1)*:**
  - Returns employees in departments/branches managed by `managerId` (`OwnershipGuard.EnsureSelfOrPermission` unless `Employee.ManageAny` / `Employee.List`).
- **`GET api/employee/celebrations?days=30` (`[Authorize]`) *(Keka UI API — Home Celebrations Card)*:**
  - Computes upcoming Birthdays (month & day only, **omitting birth year** for privacy) and Work Anniversaries (from `WorkHistory` / `DateCreated`) over the next `N` days (capped `1..60`): returns `{ employeeId, fullName, departmentName, eventType: "Birthday" | "WorkAnniversary", eventDate, yearsOfService? }`.
- **`GET api/leave-request/on-leave-today` (`[Authorize]`) *(Keka UI API — Home "Who's Out Today")*:**
  - Returns non-sensitive directory view of active employees with an `Approved` leave covering today: `{ employeeId, employeeName, departmentName, branchName, startDate, endDate, isHalfDay }` (omits private `reason`). Needed because regular employees lack `LeaveRequest.List`.

#### 2A.4. Organization Structure & Batch Sub-Resource Bug Fixes
- **Branch Update Manager Wipeout & Request Fix:**
  - [BranchRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/BranchRepository.cs): In `UpdateBranchAsync`, preserve `existing.ManagerId` (currently overwritten to `null` because `BranchModel` lacks `ManagerId`) and guard `Add/Assign` empty `EmployeeId` arrays in [AssignBranchEmployeeCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Branch/AssignBranchEmployee/AssignBranchEmployeeCommandHandler.cs) (`400 BadRequestException`). Remove unused `ManagerId` from `AssignBranchEmployeeRequest` (or explicitly invoke manager assignment).
- **Department Missing `await`, Nullable `ManagerId` & Permission Alignment:**
  - [DepartmentRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/DepartmentRepository.cs) line 121: add missing `await` to `_dbContext.SaveChangesAsync()`.
  - Change [UpdateDepartmentRequestModel.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Department/UpdateDepartment/UpdateDepartmentRequestModel.cs) `ManagerId` from non-nullable `Guid` to `Guid?`.
  - Fix [DepartmentController.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/Controllers/DepartmentController.cs) `[HasPermission]` attributes (`GET /{id}` -> `Department.Get`, `POST /list` -> `Department.List`, `POST /department-employee-list` -> `Department.Employee-List`).
- **Education / WorkHistory Empty Array Guard:**
  - In `CreateEmployeeEducationCommandHandler` & `CreateEmployeeWorkHistoryCommandHandler`, reject `null` or empty lists (`Count == 0`) with `BadRequestException` before repository calls `.First()`.

---

### Track 2B — Parallel With UI Phase 3 (Synced Before UI Phase 4)

#### 2B.1. RBAC Permission Readback, Atomic Sync & Role Bug Fixes
- **`GET api/role/{roleId}` Permission Readback:**
  - Update [GetRoleDetailResponse.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/AuthService/Role/GetRoleDetails/GetRoleDetailResponse.cs) to include `public List<PermissionResponseModel> Permissions { get; set; } = new();` (full `{ id, name, description, isActive }` objects, projected cleanly in [RoleRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/AuthRepository/RoleRepository.cs)). Returning full objects lets Role Detail views render names directly without extra lookups while allowing the RBAC Matrix to build `new Set(role.permissions.map(p => p.id))` in O(1).
- **`PUT api/role/{roleId:guid}/permissions` (`Role.Assign-Permission`):**
  - Body: `{ permissionIds: Guid[] }`. Validates every `permissionId` exists, adds missing `Role_Permission` rows and removes deselected ones in one `SaveChangesAsync()` transaction (replaces N sequential `assign-permission` + `revoke-permission` calls).
- **Fix Role Update & Status Bugs:**
  - In `RoleRepository.UpdateAsync`: fetch with `AsNoTracking()` (or mutate tracked entity directly) to avoid EF tracking collision, and copy `CreatedBy`/`DateCreated`.
  - In [RoleStatusCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/AuthService/Role/RoleStatus/RoleStatusCommandHandler.cs): only reject with `ConflictException` when deactivating (`if (!request.IsActive && hasAssigned)`), so inactive roles can still be reactivated (`IsActive = true`).

#### 2B.2. Admin User Directory (`UserController`) *(Previously P1)*
- Add `User.List = "User.List"` and `User.Status = "User.Status"` to [Permissions.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/Authorization/Permissions.cs).
- **`POST api/user/list` (`Permissions.UserList`):** Server-paginated (`ModelFilterBase` + `search`, `roleId?`, `isActive?`) returning `UserListResponse` (`collection: [{ userId, employeeId, employeeName, email, userName, roleId, roleName, isActive, lastLoginAt }]`, `totalRecords`).
- **`PATCH api/user/{userId:guid}/status` (`Permissions.UserStatus`):** Body `{ isActive: bool }`. Prevents deactivating `Constants.AdminUserId` (`ForbiddenException`), updates `User.IsActive`, and revokes all refresh tokens when suspending (`isActive == false`).

#### 2B.3. LeaveType Duplication, Uniform Pagination, Swagger & Schema Cleanup *(Previously P2)*
- **Duplicate LeaveType Check:** Validate unique LeaveType `Name` on Create/Update in Handlers (`AlreadyExistsException`) via `ILeaveTypeService.IsLeaveTypeNameExistAsync`.
- **Consistent Server Paging:** Apply `.Skip((pageNumber - 1) * pageSize).Take(pageSize)` in `LeaveType`, `Branch`, `Department`, `Designation`, `Role`, and `Permission` `ListAsync` repositories so every `ModelFilterBase` list endpoint honors pagination identically.
- **Swagger Response Attribute Cleanup:** Fix inaccurate `[ProducesResponseType]` attributes on `PermissionController.PermissionListAsync`, `DesignationController.GetDesignationDetailsAsync`, `DepartmentController.GetDepartmentEmployeeListAsync`, `BranchController.GetBranchDetailsAsync`, and `AttendenceController` (`ClockIn`/`ClockOut`).
- **Holiday & Employee Schema Cleanup:** Drop unused `BranchId` and `IsOptional` columns from `HolidayEntity.cs`, and drop redundant `EmployeeRole` (`EmployeeRoleEnum`) from `EmployeeEntity` / `CreateEmployeeRequestModel` / `EmployeeModel` / `DataSeeder` in the same EF migration (user creates & runs migration).

---

## Future Enhancements (Post-Part 2 Backlog)

- **Nightly Auto Clock-Out Background Job (`IHostedService` / Cron):**
  - Runs automatically at **12:00 AM** to find all open `AttendanceSessionStatus.Active` sessions from prior dates and closes them cleanly (e.g., capping `ClockOutTime` or marking an auto-closed flag so missed clock-outs don't stay active indefinitely).
- **Attendance Regularization Request & Approval Workflow:**
  - Employee submits a regularization request (`POST api/attendence/regularize`) to add/update `ClockInTime` / `ClockOutTime` for a date with a reason.
  - Manager / HR / Admin reviews pending requests (`GET api/attendence/regularize/pending`) and approves/rejects (`PATCH api/attendence/regularize/{requestId}/approve` or `reject`), updating the underlying `EmployeeAttendanceEntity` and recalculating `WorkedHours` on approval.

---

## Backlog TODOs — Remove `EmployeeRoleEnum` & Hardcoded `"Employee"` Role Fallback *(Deferred)*

> Tracked for implementation after current multi-tenant testing & error checks.

### Backend (`EmpoAPI`)
- [ ] **Remove `EmployeeRoleEnum` from Entity, Models, Requests & Repositories:**
  - Drop `EmployeeRole` from [EmployeeEntity.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Entities/Employee/EmployeeEntity.cs), [CreateEmployeeRequestModel.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Employees/CreateEmployee/CreateEmployeeRequestModel.cs), [EmployeeModel.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Employees/EmployeesModel/EmployeeModel.cs), [EmployeeRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/EmployeeRepository.cs), and [TenantRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/TenantRepository.cs) (and check `EmployeeMapper` / `UpdateEmployee`).
  - Remove unused `EmployeeRoleEnum` enum files (`Empo.EmployeeService.Application/Enums/EmployeeRoleEnum.cs` & `Empo.EmployeeService.Domain/Employee/Enums/EmployeeRoleEnum.cs`).
  - Add EF Core migration to drop the `EmployeeRole` column from `Employee`.
- [ ] **Require explicit `RoleId` on Employee & User creation (remove hardcoded `"Employee"` fallback):**
  - Add `[Required] public Guid RoleId { get; set; }` to `CreateEmployeeRequestModel.cs`.
  - In [CreateEmployeeCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Employees/CreateEmployee/CreateEmployeeCommandHandler.cs): validate `RoleId != Guid.Empty` and verify the role exists and `role.IsActive` via `IRoleService.GetAsync` **before** calling `_service.AddEmployee(request)` (prevents creating an `Employee` row without a `User` row), then pass `RoleId` in `CreateUserCommand`.
  - In [CreateUserCommandHandler.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/AuthService/CreateUser/CreateUserCommandHandler.cs): require non-empty `RoleId` (throw `BadRequestException` if missing/empty, check `role.IsActive`), and remove `GetDefaultEmployeeRoleIdAsync()`.
  - Remove `GetDefaultEmployeeRoleIdAsync()` from `IRoleService` and [RoleRepository.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Repositories/AuthRepository/RoleRepository.cs).
- [ ] **Ensure `Role.List` access for HR / Employee Creators:**
  - `POST /api/role/list` in [RoleController.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/Controllers/RoleController.cs) requires `Permissions.RoleList` (`"Role.List"`). Any HR role configured with `Employee.Create` must also include `Role.List` so it can populate the role dropdown.

### Frontend (`JustFlowWeb`)
- [ ] Switch `CreateEmployeeDrawer.jsx` from `employeeRole` to a `roleId` dropdown populated via `POST /api/role/list` (gated on `Role.List` permission).
- [ ] Remove `EmployeeRoleEnum` / `EMPLOYEE_ROLE_LABELS` from `src/shared/lib/enums.js`, `src/features/employees/components/OverviewTab.jsx`, and `src/features/employees/components/ProfileHeaderCard.jsx`.
