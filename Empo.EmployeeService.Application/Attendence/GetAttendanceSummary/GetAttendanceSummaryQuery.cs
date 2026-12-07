using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Attendence.GetAttendanceSummary;

public class GetAttendanceSummaryQuery : IQuery<AttendanceSummaryModel>
{
    public Guid EmployeeId { get; }
    public int Year { get; }
    public int Month { get; }

    private GetAttendanceSummaryQuery(Guid employeeId, int year, int month)
    {
        EmployeeId = employeeId;
        Year = year;
        Month = month;
    }

    public static GetAttendanceSummaryQuery Create(Guid employeeId, int? year, int? month)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        return new GetAttendanceSummaryQuery(employeeId, year ?? today.Year, month ?? today.Month);
    }
}
