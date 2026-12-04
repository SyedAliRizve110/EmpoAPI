using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.CalculateLeaveDays;

public class CalculateLeaveDaysQuery : IQuery<LeaveDaysCalculationModel>
{
    public Guid EmployeeId { get; private set; }
    public DateTime StartDate { get; private set; }
    public DateTime EndDate { get; private set; }
    public bool IsHalfDay { get; private set; }

    public static CalculateLeaveDaysQuery Create(Guid employeeId, DateTime startDate, DateTime endDate, bool isHalfDay = false)
    {
        return new CalculateLeaveDaysQuery
        {
            EmployeeId = employeeId,
            StartDate = startDate,
            EndDate = endDate,
            IsHalfDay = isHalfDay
        };
    }
}
