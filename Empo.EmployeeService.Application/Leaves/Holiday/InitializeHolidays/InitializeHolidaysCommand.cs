using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.Holiday.InitializeHolidays;

public class InitializeHolidaysCommand : CommandBase<InitializeHolidaysResponse>
{
    public int Year { get; }

    private InitializeHolidaysCommand(int year)
    {
        Year = year;
    }

    public static InitializeHolidaysCommand Create(InitializeHolidaysRequest? request)
    {
        return new InitializeHolidaysCommand(request?.Year ?? DateTime.Today.Year);
    }
}
