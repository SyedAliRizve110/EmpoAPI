using Empo.EmployeeService.Application.Leaves.LeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AdjustLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.InitializeLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.ListLeaveBalance;
using Empo.EmployeeService.Application.Models;
using Empo.EmployeeService.Infrastructure.Data.Entities.Leave;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.LeaveRepository;

public class LeaveBalanceRepository : ILeaveBalanceService
{
    private readonly EmployeeContext _dbContext;

    public LeaveBalanceRepository(EmployeeContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task<bool> IsLeaveBalanceTypeExist(Guid employeeId, int year, List<Guid> leaveTypeIds)
    {
        var existingLeaveBalances = await _dbContext.EmployeeLeaveBalance
            .Where(lb => lb.EmployeeId == employeeId && lb.Year == year && leaveTypeIds.Contains(lb.LeaveTypeId))
            .ToListAsync();
        return existingLeaveBalances.Any();
    }

    public async Task<List<LeaveBalanceModel>> GetByEmployeeIdAsync(Guid employeeId, int? year = null)
    {
        var query = _dbContext.EmployeeLeaveBalance
            .Include(b => b.LeaveType)
            .Include(b => b.Employee)
            .Where(b => b.EmployeeId == employeeId);

        if (year.HasValue)
        {
            query = query.Where(b => b.Year == year.Value);
        }

        var balances = await query
            .OrderBy(b => b.Year)
            .ThenBy(b => b.LeaveType.Name)
            .Select(b => new LeaveBalanceModel
            {
                Id = b.Id,
                EmployeeId = b.EmployeeId,
                EmployeeName = (b.Employee.FirstName + " " + b.Employee.LastName).Trim(),
                LeaveTypeId = b.LeaveTypeId,
                LeaveTypeName = b.LeaveType != null ? b.LeaveType.Name : string.Empty,
                Year = b.Year,
                TotalAllocated = b.TotalAllocated,
                Used = b.Used,
                Available = b.TotalAllocated - b.Used
            })
            .AsNoTracking()
            .ToListAsync();

        return balances;
    }

    public async Task<LeaveBalanceDto> AdjustAsync(AdjustLeaveBalanceRequest request)
    {
        int targetYear = request.Year > 0 ? request.Year : DateTime.UtcNow.Year;

        EmployeeLeaveBalanceEntity? balance = null;
        if (request.Id.HasValue && request.Id.Value != Guid.Empty)
        {
            balance = await _dbContext.EmployeeLeaveBalance
                .FirstOrDefaultAsync(b => b.Id == request.Id.Value);
        }
        else
        {
            balance = await _dbContext.EmployeeLeaveBalance
                .FirstOrDefaultAsync(b => b.EmployeeId == request.EmployeeId &&
                                          b.LeaveTypeId == request.LeaveTypeId &&
                                          b.Year == targetYear);
        }

        if (balance == null)
        {
            return new LeaveBalanceDto();
        }

        if (request.TotalAllocated.HasValue)
        {
            balance.TotalAllocated = request.TotalAllocated.Value;
        }
        else if (request.AdjustmentDays.HasValue)
        {
            balance.TotalAllocated += request.AdjustmentDays.Value;
        }

        if (request.Used.HasValue)
        {
            balance.Used = request.Used.Value;
        }

        await _dbContext.SaveChangesAsync();
        return new LeaveBalanceDto { Id = balance.Id };
    }

    public async Task<bool> AddLeaveBalance(AddLeaveBalanceRequest request)
    {
        var balances = request.LeaveBalances.Select(x =>
            new EmployeeLeaveBalanceEntity
            {
                EmployeeId = request.EmployeeId,
                LeaveTypeId = x.LeaveTypeId,
                Year = request.Year,
                TotalAllocated = x.TotalAllocated,
                Used = 0
            }).ToList();

        await _dbContext.EmployeeLeaveBalance.AddRangeAsync(balances);

        await _dbContext.SaveChangesAsync();

        return true;
    }

    public async Task<bool> IsYearInitializedAsync(int year)
    {
        return await _dbContext.EmployeeLeaveBalance.AnyAsync(b => b.Year == year);
    }

    public async Task<InitializeLeaveBalanceResponse> InitializeYearBalancesAsync(InitializeLeaveBalanceRequest request)
    {
        var employeeQuery = _dbContext.Employee
            .AsNoTracking()
            .Where(e => e.IsActive);

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
        {
            employeeQuery = employeeQuery.Where(e => e.DepartmentId == request.DepartmentId.Value);
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            employeeQuery = employeeQuery.Where(e => e.BranchId == request.BranchId.Value);
        }

        var employeeIds = await employeeQuery
            .Select(e => e.Id)
            .ToListAsync();

        var leaveTypeQuery = _dbContext.LeaveType
            .AsNoTracking()
            .Where(lt => lt.IsActive);

        if (request.LeaveTypeIds != null && request.LeaveTypeIds.Count > 0)
        {
            var requestedIds = request.LeaveTypeIds.Distinct().ToList();
            leaveTypeQuery = leaveTypeQuery.Where(lt => requestedIds.Contains(lt.Id));
        }

        var leaveTypes = await leaveTypeQuery
            .Select(lt => new { lt.Id, lt.DefaultDaysPerYear })
            .ToListAsync();

        if (employeeIds.Count == 0 || leaveTypes.Count == 0)
        {
            return new InitializeLeaveBalanceResponse
            {
                Year = request.Year,
                EmployeesProcessed = employeeIds.Count,
                BalancesCreated = 0
            };
        }

        var newBalances = new List<EmployeeLeaveBalanceEntity>();
        foreach (var employeeId in employeeIds)
        {
            foreach (var leaveType in leaveTypes)
            {
                newBalances.Add(new EmployeeLeaveBalanceEntity
                {
                    EmployeeId = employeeId,
                    LeaveTypeId = leaveType.Id,
                    Year = request.Year,
                    TotalAllocated = leaveType.DefaultDaysPerYear,
                    Used = 0
                });
            }
        }

        if (newBalances.Count > 0)
        {
            await _dbContext.EmployeeLeaveBalance.AddRangeAsync(newBalances);
            await _dbContext.SaveChangesAsync();
        }

        return new InitializeLeaveBalanceResponse
        {
            Year = request.Year,
            EmployeesProcessed = employeeIds.Count,
            BalancesCreated = newBalances.Count
        };
    }

    public async Task<LeaveBalanceListResponse> ListAsync(LeaveBalanceListRequest request)
    {
        var query = _dbContext.EmployeeLeaveBalance
            .Include(b => b.LeaveType)
            .Include(b => b.Employee)
            .AsNoTracking()
            .AsQueryable();

        if (request.Year.HasValue)
        {
            query = query.Where(b => b.Year == request.Year.Value);
        }

        if (request.EmployeeId.HasValue && request.EmployeeId.Value != Guid.Empty)
        {
            query = query.Where(b => b.EmployeeId == request.EmployeeId.Value);
        }

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
        {
            query = query.Where(b => b.Employee.DepartmentId == request.DepartmentId.Value);
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            query = query.Where(b => b.Employee.BranchId == request.BranchId.Value);
        }

        if (request.LeaveTypeId.HasValue && request.LeaveTypeId.Value != Guid.Empty)
        {
            query = query.Where(b => b.LeaveTypeId == request.LeaveTypeId.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var likeSearch = $"%{request.Search.Trim()}%";
            query = query.Where(b =>
                EF.Functions.Like(b.Employee.FirstName, likeSearch) ||
                EF.Functions.Like(b.Employee.LastName, likeSearch) ||
                EF.Functions.Like(b.Employee.Email, likeSearch) ||
                EF.Functions.Like(b.LeaveType.Name, likeSearch));
        }

        var totalRecords = await query.CountAsync();

        var collection = await query
            .OrderByDescending(b => b.Year)
            .ThenBy(b => b.Employee.FirstName)
            .ThenBy(b => b.LeaveType.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(b => new LeaveBalanceModel
            {
                Id = b.Id,
                EmployeeId = b.EmployeeId,
                EmployeeName = (b.Employee.FirstName + " " + b.Employee.LastName).Trim(),
                LeaveTypeId = b.LeaveTypeId,
                LeaveTypeName = b.LeaveType != null ? b.LeaveType.Name : string.Empty,
                Year = b.Year,
                TotalAllocated = b.TotalAllocated,
                Used = b.Used,
                Available = b.TotalAllocated - b.Used
            })
            .ToListAsync();

        return new LeaveBalanceListResponse
        {
            Collection = collection,
            TotalRecords = totalRecords
        };
    }
}
