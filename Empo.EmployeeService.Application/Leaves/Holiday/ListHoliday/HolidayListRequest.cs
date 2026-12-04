using Empo.BuildingBlocks.Application.SharedModels;

namespace Empo.EmployeeService.Application.Leaves.Holiday.ListHoliday;

public class HolidayListRequest : ModelFilterBase
{
    public int? Year { get; set; }
    public string? Search { get; set; }
}
