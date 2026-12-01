# Leave Module — Phase-Wise Implementation Plan

> **Reference**: All implementations in this plan must strictly follow [architecture.md](file:///c:/Users/aliri/source/repos/EmpoAPI/Architecture/architecture.md).  
> **Scope**: New APIs only for completing the Leave Management module (`Holiday`, `LeaveType`, `LeaveBalance`, `LeaveRequest`). Existing code and bug fixes are out of scope.

---

## Core Architectural Rules (Mandatory for Every Phase)

1. **Strict 3-Layer Separation**:
   - `Empo.EmloyeeService.Api` → Controllers, `Permissions.cs`, `DependencyInjection.cs`
   - `Empo.EmployeeService.Application` → Requests, Responses, Models, DTOs, Commands/Queries, Handlers, `I*Service` interfaces
   - `Empo.EmployeeService.Infrastructure` → Repositories, `EmployeeMapper.cs`, `EmployeeContext.cs`
2. **Validation & Exception Handling in Handlers ONLY**:
   - **Never** throw exceptions inside Repository classes (`Infrastructure`).
   - All input validation, existence checks, and state checks **must** live in `CommandHandler` / `QueryHandler` (`Application`).
   - Always throw `AppException` subclasses (`BadRequestException`, `NotFoundException`, `AlreadyExistsException`, `ConflictException`) — never raw `Exception`.
3. **Pure Data-Access Repositories**:
   - Repositories expose read/write methods plus lightweight boolean check helpers (`Is{Entity}ExistAsync`, `Is{Entity}{Condition}`) consumed by handlers.
4. **Controller & Route Rules**:
   - `[ApiController]`, `[Authorize]`, `[HasPermission(Permissions.*)]`, `[ProducesResponseType]`.
   - Use route constraints like `{leaveId:guid}` or distinct prefixes so routes never collide.
   - All controllers dispatch via `IMediator` and return `Ok(result)`.

---

## Overview of Phases

| Phase | Target Controller | New Endpoints | Purpose |
|---|---|---|---|
| **Phase 1** | `HolidayController` *(new)* | `POST api/holiday`, `PUT api/holiday`, `DELETE api/holiday/{id}`, `POST api/holiday/list` | Manage company & branch holidays (entity & DbSet already exist) |
| **Phase 2** | `LeaveTypeController` | `GET api/leave-type/active`, `PATCH api/leave-type/{id}/status` | Dropdown list of active leave types & soft enable/disable |
| **Phase 3** | `LeaveBalanceController` | `POST api/leave-balance/initialize`, `POST api/leave-balance/list` | Bulk yearly balance initialization & HR/Admin balance overview |
| **Phase 4** | `LeaveRequestController` | `GET api/leave-request/{leaveId:guid}`, `PUT api/leave-request/{leaveId:guid}`, `POST api/leave-request/list`, `GET api/leave-request/on-leave-today` | Single request details, editing pending requests, HR global filter list, daily on-leave roster |

---

## Phase 1: Holiday Management API (`HolidayController`)

> **Existing Foundation**: `HolidayEntity` (`Name`, `Date`, `IsOptional`, `BranchId`) and `EmployeeContext.Holiday` already exist — **no EF migration is required**.

### Endpoints

| Method | Route | Permission | Handler Return Type |
|---|---|---|---|
| `POST` | `api/holiday` | `Permissions.HolidayCreate` (`"Holiday.Create"`) | `HolidayDto` |
| `PUT` | `api/holiday` | `Permissions.HolidayUpdate` (`"Holiday.Update"`) | `HolidayDto` |
| `DELETE` | `api/holiday/{id:guid}` | `Permissions.HolidayDelete` (`"Holiday.Delete"`) | `bool` |
| `POST` | `api/holiday/list` | `Permissions.HolidayList` (`"Holiday.List"`) | `HolidayListResponse` |

### Files to Create

#### 1. Application (`Empo.EmployeeService.Application`)
- `Models/HolidayDto.cs` (`public Guid Id { get; set; }`)
- `Leaves/Holiday/HolidayModel.cs` (`Id`, `Name`, `Date` (`DateOnly`), `IsOptional`, `BranchId`, `BranchName`)
- `Leaves/Holiday/IHolidayService.cs`:
  - `Task<HolidayDto> AddAsync(CreateHolidayRequest request);`
  - `Task<HolidayDto> UpdateAsync(UpdateHolidayRequest request);`
  - `Task<bool> DeleteAsync(Guid id);`
  - `Task<HolidayListResponse> ListAsync(HolidayListRequest request);`
  - `Task<bool> IsHolidayExistAsync(Guid id);`
  - `Task<bool> IsHolidayDuplicateAsync(string name, DateOnly date, Guid? branchId, Guid? excludeId = null);`
- `Leaves/Holiday/CreateHoliday/`:
  - `CreateHolidayRequest.cs` (`[Required] Name`, `[Required] DateOnly Date`, `bool IsOptional`, `Guid? BranchId`)
  - `CreateHolidayCommand.cs` (`CommandBase<HolidayDto>`)
  - `CreateHolidayCommandHandler.cs`
- `Leaves/Holiday/UpdateHoliday/`:
  - `UpdateHolidayRequest.cs` (`[Required] Id`, `[Required] Name`, `[Required] DateOnly Date`, `bool IsOptional`, `Guid? BranchId`)
  - `UpdateHolidayCommand.cs` (`CommandBase<HolidayDto>`)
  - `UpdateHolidayCommandHandler.cs`
- `Leaves/Holiday/DeleteHoliday/`:
  - `DeleteHolidayCommand.cs` (`CommandBase<bool>`)
  - `DeleteHolidayCommandHandler.cs`
- `Leaves/Holiday/ListHoliday/`:
  - `HolidayListRequest.cs` (extends `ModelFilterBase`; adds `int? Year`, `Guid? BranchId`, `bool? IsOptional`, `string? Search`)
  - `HolidayListResponse.cs` (`List<HolidayModel> Collection`, `int TotalRecords`)
  - `HolidayListQuery.cs` (`IQuery<HolidayListResponse>`)
  - `HolidayListQueryHandler.cs`

#### 2. Infrastructure (`Empo.EmployeeService.Infrastructure`)
- `Data/Repositories/LeaveRepository/HolidayRepository.cs` (implements `IHolidayService`, pure EF Core queries/writes, no exceptions)
- `Data/Mappers/EmployeeMapper.cs` — add `#region Holiday` (`CreateMap` with `.ReverseMap()` for `HolidayEntity`, `HolidayModel`, `CreateHolidayRequest`, `UpdateHolidayRequest`)

#### 3. API (`Empo.EmloyeeService.Api`)
- `Authorization/Permissions.cs` — add `#region Holiday` (`HolidayCreate`, `HolidayUpdate`, `HolidayDelete`, `HolidayList`)
- `DependencyInjection.cs` — register `services.AddScoped<IHolidayService, HolidayRepository>();`
- `Controllers/HolidayController.cs` (`[Route("api/holiday")]`)

### Handler Validations
- **Create**: Reject empty `Name` (`BadRequestException`); if `BranchId.HasValue`, verify `_branchService.IsBranchExist(BranchId.Value)` (`NotFoundException`); check `IsHolidayDuplicateAsync` (`AlreadyExistsException`).
- **Update**: Verify `IsHolidayExistAsync(request.Id)` (`NotFoundException`); verify `BranchId` if provided (`NotFoundException`); check duplicate excluding `request.Id` (`AlreadyExistsException`).
- **Delete**: Verify `IsHolidayExistAsync(command.Id)` (`NotFoundException`).

---

## Phase 2: LeaveType Enhancements (`LeaveTypeController`)

### Endpoints

| Method | Route | Permission | Handler Return Type |
|---|---|---|---|
| `GET` | `api/leave-type/active` | `Permissions.LeaveTypeGet` | `List<LeaveTypeRequestModel>` |
| `PATCH` | `api/leave-type/{id:guid}/status` | `Permissions.LeaveTypeManage` | `LeaveTypeDto` |

### Files to Create / Update

#### 1. Application (`Empo.EmployeeService.Application`)
- Update `Leaves/LeaveType/ILeaveTypeService.cs`:
  - `Task<List<LeaveTypeRequestModel>> GetActiveAsync();`
  - `Task<LeaveTypeDto> UpdateStatusAsync(Guid id, bool isActive);`
  - `Task<bool> IsLeaveTypeExistAsync(Guid id);`
- `Leaves/LeaveType/GetActiveLeaveTypes/`:
  - `GetActiveLeaveTypesQuery.cs` (`IQuery<List<LeaveTypeRequestModel>>`)
  - `GetActiveLeaveTypesQueryHandler.cs`
- `Leaves/LeaveType/UpdateLeaveTypeStatus/`:
  - `UpdateLeaveTypeStatusRequest.cs` (`bool IsActive`)
  - `UpdateLeaveTypeStatusCommand.cs` (`CommandBase<LeaveTypeDto>`)
  - `UpdateLeaveTypeStatusCommandHandler.cs`

#### 2. Infrastructure (`Empo.EmployeeService.Infrastructure`)
- Update `Data/Repositories/LeaveRepository/LeaveTypeRepository.cs` — implement `GetActiveAsync`, `UpdateStatusAsync`, `IsLeaveTypeExistAsync` (pure EF Core, no exceptions)

#### 3. API (`Empo.EmloyeeService.Api`)
- Update `Controllers/LeaveTypeController.cs` — add `GetActiveLeaveTypes` and `UpdateLeaveTypeStatus` actions *(note: place `"active"` before `"{id}"` or constrain `{id:guid}` so `"active"` does not match `{id}`)*

### Handler Validations
- **UpdateLeaveTypeStatus**: Verify `command.Id != Guid.Empty` (`BadRequestException`) and `await _service.IsLeaveTypeExistAsync(command.Id)` (`NotFoundException`).

---

## Phase 3: LeaveBalance Enhancements (`LeaveBalanceController`)

### Endpoints

| Method | Route | Permission | Handler Return Type |
|---|---|---|---|
| `POST` | `api/leave-balance/initialize` | `Permissions.LeaveBalanceInitialize` (`"LeaveBalance.Initialize"`) | `InitializeLeaveBalanceResponse` *(or `int` count of created records)* |
| `POST` | `api/leave-balance/list` | `Permissions.LeaveBalanceList` (`"LeaveBalance.List"`) | `LeaveBalanceListResponse` |

### Files to Create / Update

#### 1. Application (`Empo.EmployeeService.Application`)
- Update `Leaves/LeaveBalance/ILeaveBalanceService.cs`:
  - `Task<InitializeLeaveBalanceResponse> InitializeYearBalancesAsync(InitializeLeaveBalanceRequest request);`
  - `Task<LeaveBalanceListResponse> ListAsync(LeaveBalanceListRequest request);`
- `Leaves/LeaveBalance/InitializeLeaveBalance/`:
  - `InitializeLeaveBalanceRequest.cs` (`[Range(2000, 2100)] int Year`, `List<Guid>? LeaveTypeIds` *(optional — defaults to all active leave types)*, `Guid? DepartmentId`, `Guid? BranchId`)
  - `InitializeLeaveBalanceResponse.cs` (`int Year`, `int EmployeesProcessed`, `int BalancesCreated`)
  - `InitializeLeaveBalanceCommand.cs` (`CommandBase<InitializeLeaveBalanceResponse>`)
  - `InitializeLeaveBalanceCommandHandler.cs`
- `Leaves/LeaveBalance/ListLeaveBalance/`:
  - `LeaveBalanceListRequest.cs` (extends `ModelFilterBase`; adds `int? Year`, `Guid? EmployeeId`, `Guid? DepartmentId`, `Guid? BranchId`, `Guid? LeaveTypeId`, `string? Search`)
  - `LeaveBalanceListResponse.cs` (`List<LeaveBalanceModel> Collection`, `int TotalRecords`)
  - `LeaveBalanceListQuery.cs` (`IQuery<LeaveBalanceListResponse>`)
  - `LeaveBalanceListQueryHandler.cs`

#### 2. Infrastructure (`Empo.EmployeeService.Infrastructure`)
- Update `Data/Repositories/LeaveRepository/LeaveBalanceRepository.cs`:
  - `InitializeYearBalancesAsync`: Loads active employees (optionally filtered by `DepartmentId`/`BranchId`) and active leave types, skips any `(EmployeeId, LeaveTypeId, Year)` tuple that already exists, inserts missing `EmployeeLeaveBalanceEntity` rows with `TotalAllocated = leaveType.DefaultDaysPerYear` and `Used = 0`, saves in a single `SaveChangesAsync()`.
  - `ListAsync`: Paginated query (`Skip` / `Take` from `ModelFilterBase`) projecting `LeaveBalanceModel` with `DepartmentName` / `BranchName` filters as needed.

#### 3. API (`Empo.EmloyeeService.Api`)
- Update `Authorization/Permissions.cs` — add `LeaveBalanceInitialize` and `LeaveBalanceList` under `#region LeaveBalance`
- Update `Controllers/LeaveBalanceController.cs` — add `InitializeLeaveBalanceAsync` and `GetLeaveBalanceListAsync`

### Handler Validations
- **Initialize**: Validate `Year >= 2000` (`BadRequestException`); if `DepartmentId` or `BranchId` is provided, verify existence via `_deptService` / `_branchService` (`NotFoundException`); if `LeaveTypeIds` are provided, verify they exist via `_leaveTypeService` (`NotFoundException`).
- **List**: Validate `PageNumber >= 1` / `PageSize >= 1` (already guarded by `ModelFilterBase`).

---

## Phase 4: LeaveRequest Enhancements (`LeaveRequestController`)

### Endpoints

| Method | Route | Permission | Handler Return Type |
|---|---|---|---|
| `GET` | `api/leave-request/{leaveId:guid}` | `Permissions.LeaveRequestGet` | `LeaveRequestModel` |
| `PUT` | `api/leave-request/{leaveId:guid}` | `Permissions.LeaveRequestUpdate` (`"LeaveRequest.Update"`) | `LeaveRequestDto` |
| `POST` | `api/leave-request/list` | `Permissions.LeaveRequestList` (`"LeaveRequest.List"`) | `LeaveRequestListResponse` |
| `GET` | `api/leave-request/on-leave-today` | `Permissions.LeaveRequestOnLeave` (`"LeaveRequest.OnLeave"`) | `List<LeaveRequestModel>` |

### Files to Create / Update

#### 1. Application (`Empo.EmployeeService.Application`)
- Update `Leaves/LeaveRequest/ILeaveRequestService.cs`:
  - `Task<LeaveRequestModel?> GetByIdAsync(Guid leaveId);`
  - `Task<LeaveRequestDto> UpdateAsync(Guid leaveId, UpdateLeaveRequestRequest request);`
  - `Task<LeaveRequestListResponse> ListAsync(LeaveRequestListRequest request);`
  - `Task<List<LeaveRequestModel>> GetOnLeaveByDateAsync(DateTime date, Guid? branchId = null, Guid? departmentId = null);`
  - `Task<bool> IsLeaveRequestExistsByIdAsync(Guid leaveId);` *(checks existence regardless of status for `GET {leaveId}`)*
- `Leaves/LeaveRequest/GetLeaveRequestDetails/`:
  - `GetLeaveRequestDetailsQuery.cs` (`IQuery<LeaveRequestModel>`)
  - `GetLeaveRequestDetailsQueryHandler.cs`
- `Leaves/LeaveRequest/UpdateLeaveRequest/`:
  - `UpdateLeaveRequestRequest.cs` (`[Required] Guid LeaveTypeId`, `[Required] DateTime StartDate`, `[Required] DateTime EndDate`, `decimal? NumberOfDays`, `string? Reason`)
  - `UpdateLeaveRequestCommand.cs` (`CommandBase<LeaveRequestDto>`)
  - `UpdateLeaveRequestCommandHandler.cs`
- `Leaves/LeaveRequest/ListLeaveRequests/`:
  - `LeaveRequestListRequest.cs` (extends `ModelFilterBase`; adds `LeaveRequestStatus? Status`, `Guid? EmployeeId`, `Guid? DepartmentId`, `Guid? BranchId`, `Guid? LeaveTypeId`, `DateTime? FromDate`, `DateTime? ToDate`, `string? Search`)
  - `LeaveRequestListResponse.cs` (`List<LeaveRequestModel> Collection`, `int TotalRecords`)
  - `LeaveRequestListQuery.cs` (`IQuery<LeaveRequestListResponse>`)
  - `LeaveRequestListQueryHandler.cs`
- `Leaves/LeaveRequest/GetOnLeaveToday/`:
  - `GetOnLeaveTodayQuery.cs` (`DateTime? Date`, `Guid? BranchId`, `Guid? DepartmentId` → `IQuery<List<LeaveRequestModel>>`)
  - `GetOnLeaveTodayQueryHandler.cs`

#### 2. Infrastructure (`Empo.EmployeeService.Infrastructure`)
- Update `Data/Repositories/LeaveRepository/LeaveRequestRepository.cs`:
  - `GetByIdAsync`: Queries `LeaveRequest` projecting via existing `ProjectToModel`.
  - `UpdateAsync`: Updates `LeaveTypeId`, `StartDate`, `EndDate`, `NumberOfDays`, `Reason` and calls `SaveChangesAsync()`.
  - `ListAsync`: Applies optional filters (`Status`, `EmployeeId`, `DepartmentId`, `BranchId`, `LeaveTypeId`, date range, `Search`) + pagination (`PageNumber`, `PageSize`) ordered by `AppliedAt` descending.
  - `GetOnLeaveByDateAsync`: Returns `Status == LeaveRequestStatus.Approved` where `StartDate.Date <= targetDate && EndDate.Date >= targetDate` (with optional `BranchId` / `DepartmentId` filters).

#### 3. API (`Empo.EmloyeeService.Api`)
- Update `Authorization/Permissions.cs` — add `LeaveRequestUpdate`, `LeaveRequestList`, `LeaveRequestOnLeave` under `#region LeaveRequest`
- Update `Controllers/LeaveRequestController.cs`:
  - Add the 4 actions.
  - Use `{leaveId:guid}` constraint on `GET {leaveId:guid}` and `PUT {leaveId:guid}` so literal routes like `on-leave-today` and `manager/{managerId}` never collide.

### Handler Validations
- **GetLeaveRequestDetails**: Validate `query.LeaveId != Guid.Empty` (`BadRequestException`); fetch via `GetByIdAsync` and throw `NotFoundException("LeaveRequest", query.LeaveId)` if `null`.
- **UpdateLeaveRequest**: Validate `LeaveId != Guid.Empty` and `LeaveTypeId != Guid.Empty` (`BadRequestException`); verify `IsLeaveRequestExistAsync(command.LeaveId)` (exists **and** `Status == Pending` — throw `BadRequestException` or `NotFoundException`); verify `_leaveTypeService.GetAsyncById(request.LeaveTypeId) != null` (`NotFoundException`); validate `StartDate.Date <= EndDate.Date` and `numberOfDays > 0` (`BadRequestException`).
- **GetOnLeaveToday**: If `BranchId` / `DepartmentId` is passed, optionally validate existence via `_branchService` / `_deptService` (`NotFoundException`).

---

## Complete New Endpoint & Permission Matrix

| Phase | HTTP & Route | Permission Constant | Permission Value |
|---|---|---|---|
| 1 | `POST api/holiday` | `Permissions.HolidayCreate` | `"Holiday.Create"` |
| 1 | `PUT api/holiday` | `Permissions.HolidayUpdate` | `"Holiday.Update"` |
| 1 | `DELETE api/holiday/{id:guid}` | `Permissions.HolidayDelete` | `"Holiday.Delete"` |
| 1 | `POST api/holiday/list` | `Permissions.HolidayList` | `"Holiday.List"` |
| 2 | `GET api/leave-type/active` | `Permissions.LeaveTypeGet` | `"LeaveType.Get"` |
| 2 | `PATCH api/leave-type/{id:guid}/status` | `Permissions.LeaveTypeManage` | `"LeaveType.Manage"` |
| 3 | `POST api/leave-balance/initialize` | `Permissions.LeaveBalanceInitialize` | `"LeaveBalance.Initialize"` |
| 3 | `POST api/leave-balance/list` | `Permissions.LeaveBalanceList` | `"LeaveBalance.List"` |
| 4 | `GET api/leave-request/{leaveId:guid}` | `Permissions.LeaveRequestGet` | `"LeaveRequest.Get"` |
| 4 | `PUT api/leave-request/{leaveId:guid}` | `Permissions.LeaveRequestUpdate` | `"LeaveRequest.Update"` |
| 4 | `POST api/leave-request/list` | `Permissions.LeaveRequestList` | `"LeaveRequest.List"` |
| 4 | `GET api/leave-request/on-leave-today` | `Permissions.LeaveRequestOnLeave` | `"LeaveRequest.OnLeave"` |

---

## Verification Checklist (After Each Phase)

1. Zero `throw new` statements in any `*Repository.cs` file — all validations & `AppException` throws live in `*CommandHandler.cs` / `*QueryHandler.cs`.
2. New service interfaces registered in [DependencyInjection.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/DependencyInjection.cs) (Phase 1: `IHolidayService` → `HolidayRepository`).
3. New AutoMapper mappings added to [EmployeeMapper.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmployeeService.Infrastructure/Data/Mappers/EmployeeMapper.cs) (Phase 1: `HolidayEntity`).
4. New permission strings added to [Permissions.cs](file:///c:/Users/aliri/source/repos/EmpoAPI/Empo.EmloyeeService.Api/Authorization/Permissions.cs) (and seeded/assigned to Admin role if needed).
5. Project builds cleanly (`dotnet build`) with no Swagger route ambiguity warnings (`AmbiguousMatchException`).
6. Update the folder tree in [architecture.md](file:///c:/Users/aliri/source/repos/EmpoAPI/Architecture/architecture.md) once all phases are complete.
