using Empo.EmployeeService.Application.Leaves.LeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AddLeaveBalance;
using Empo.EmployeeService.Application.Leaves.LeaveBalance.AdjustLeaveBalance;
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
}
