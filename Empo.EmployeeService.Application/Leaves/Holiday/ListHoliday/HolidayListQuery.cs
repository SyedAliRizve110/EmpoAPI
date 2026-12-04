using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.Holiday.ListHoliday;

public class HolidayListQuery : IQuery<HolidayListResponse>
{
    public HolidayListRequest Request { get; private set; } = new();

    public static HolidayListQuery Create(HolidayListRequest request)
    {
        return new HolidayListQuery
        {
            Request = request
        };
    }
}
