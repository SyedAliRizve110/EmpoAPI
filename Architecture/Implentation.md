# EmpoAPI — Missing Portal APIs Implementation Plan

> **Reference**: All implementations must follow [architecture.md](file:///c:/Users/aliri/source/repos/EmpoAPI/Architecture/architecture.md) (3-layer Clean Architecture, CQRS via MediatR, validation & `AppException` throws in **Handlers only**, pure EF data-access **Repositories** with `Is...` helper methods).  
> **Note**: Critical blockers and security/ownership authorization gaps have been moved to [critical.txt](file:///c:/Users/aliri/source/repos/EmpoAPI/Architecture/critical.txt) and will be handled separately.

---

## Core Architectural Rules (Mandatory for Every Phase)

1. **Handlers Own All Validation & Exceptions**: Never `throw` inside `*Repository.cs`. Repositories expose `Is...` / `Get...` methods; Handlers validate and throw `AppException` subclasses (`BadRequestException`, `NotFoundException`, `AlreadyExistsException`, `ConflictException`).
2. **DI & Permissions**: Register every new `I*Service` → `*Repository` in `DependencyInjection.cs` and add permission constants to [Permissions.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/Authorization/Permissions.cs).
3. **Route Safety**: Use type constraints (`{id:guid}`) or explicit prefixes so routes never conflict.

---

## Phase 1 (P1 — Portal UX): Employee Org Fields, Lifecycle, Team, User List & Today Attendance

### Problems Solved
- [EmployeeModel.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Application/Employees/EmployeesModel/EmployeeModel.cs) omits `Department`, `Branch`, and `Designation` info, leaving Profile & HR Directory incomplete.
- No endpoint to activate/deactivate (offboard) an employee.
- No endpoint for Managers to view their team roster.
- No endpoint for the Admin Portal to list user accounts (`UserId`, `RoleId`, `RoleName`) or toggle user login status.
- No endpoint for the Dashboard to fetch today's Clock-In/Out status on initial load.

### Endpoints

| Controller | Method & Route | Permission | Purpose |
|---|---|---|---|
| `EmployeeController` | `GET api/employee/{employeeId}` & `POST api/employee/list` | Existing (`Employee.Get` / `Employee.List`) | Enrich `EmployeeModel` with `DepartmentId`, `DepartmentName`, `BranchId`, `BranchName`, `DesignationId`, `DesignationName` |
| `EmployeeController` | `PATCH api/employee/{employeeId:guid}/status` | `Permissions.EmployeeUpdate` | Activate / deactivate employee (`IsActive`) |
| `EmployeeController` | `GET api/employee/manager/{managerId:guid}` | `Permissions.EmployeeList` *(or `Employee.Manager-List`)* | List employees in departments/branches managed by `managerId` |
| `AttendenceController` | `GET api/attendence/{employeeId:guid}/today` | `Permissions.AttendenceClockIn` | Return today's `EmployeeAttendanceModel?` (active or latest session for today) |
| `UserController` *(new)* | `POST api/user/list` | `Permissions.UserList` (`"User.List"`) | Paginated list of users with `RoleName` & `EmployeeName` for Admin role assignment |
| `UserController` *(new)* | `PATCH api/user/{userId:guid}/status` | `Permissions.UserStatus` (`"User.Status"`) | Activate / deactivate a user login account |

### Files to Create / Update
- **Employee**:
  - Update `Employees/EmployeesModel/EmployeeModel.cs` and `EmployeeRepository.cs` (`GetEmployeeDetails` & `EmployeeListAsync` projections).
  - Add `Employees/UpdateEmployeeStatus/` (`UpdateEmployeeStatusRequest.cs`, `UpdateEmployeeStatusCommand.cs`, `UpdateEmployeeStatusCommandHandler.cs`) + `IEmployeeService.UpdateStatusAsync`.
  - Add `Employees/GetManagerEmployees/` (`GetManagerEmployeesQuery.cs`, `GetManagerEmployeesQueryHandler.cs`) + `IEmployeeService.GetByManagerIdAsync`.
  - Update `Controllers/EmployeeController.cs`.
- **Attendance**:
  - Add `Attendence/GetTodayAttendance/` (`GetTodayAttendanceQuery.cs`, `GetTodayAttendanceQueryHandler.cs`) + `IAttendanceService.GetTodaySessionAsync`.
  - Update `AttendanceRepository.cs` & `Controllers/AttendenceController.cs`.
- **User Directory**:
  - Add `AuthService/User/ListUsers/` (`UserListRequest.cs`, `UserListItemModel.cs`, `UserListResponse.cs`, `UserListQuery.cs`, `UserListQueryHandler.cs`).
  - Add `AuthService/User/UpdateUserStatus/` (`UpdateUserStatusRequest.cs`, `UpdateUserStatusCommand.cs`, `UpdateUserStatusCommandHandler.cs`).
  - Update `IUserService.cs`, `UserRepository.cs`, `Permissions.cs`, and create `Controllers/UserController.cs`.

---

## Phase 2 (P2 — Medium Polish): API Gateway, Media Polish & Cleanup

### Scope
1. **API Gateway (`Empo.ApiGateway`)**:
   - Configure **YARP** (`Yarp.ReverseProxy`) in `Empo.ApiGateway` so the React frontend calls one origin (e.g., `/employee-service/*` → `EmployeeService`, `/media-service/*` → `MediaService`).
2. **MediaService Enhancements**:
   - `DELETE api/post/{postId:guid}/comment/{commentId:guid}` (comment author or `Post.Moderate` can delete comment).
   - `PUT api/post/{postId:guid}` (post author can edit caption/content).
3. **Swagger & Schema Cleanup**:
   - Fix inaccurate `[ProducesResponseType]` attributes (`PermissionController.PermissionListAsync`, `DesignationController.GetDesignationDetailsAsync`).
   - Add an EF migration to drop unused `BranchId` and `IsOptional` columns from [HolidayEntity.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Entities/Leave/HolidayEntity.cs) if no longer needed.
