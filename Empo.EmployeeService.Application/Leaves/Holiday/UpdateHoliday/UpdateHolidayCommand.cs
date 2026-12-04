using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.Holiday.UpdateHoliday;

public class UpdateHolidayCommand : CommandBase<HolidayDto>
{
    public UpdateHolidayRequest Request { get; set; } = new();

    public static UpdateHolidayCommand Create(UpdateHolidayRequest request)
    {
        return new UpdateHolidayCommand
        {
            Request = request
        };
    }
}
