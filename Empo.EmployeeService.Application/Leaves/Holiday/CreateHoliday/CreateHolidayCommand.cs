using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.Holiday.CreateHoliday;

public class CreateHolidayCommand : CommandBase<List<HolidayDto>>
{
    public CreateHolidayRequest Request { get; set; } = new();

    public static CreateHolidayCommand Create(CreateHolidayRequest request)
    {
        return new CreateHolidayCommand
        {
            Request = request
        };
    }
}
