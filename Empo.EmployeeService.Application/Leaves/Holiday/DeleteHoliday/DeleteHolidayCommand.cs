using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.Holiday.DeleteHoliday;

public class DeleteHolidayCommand : CommandBase<bool>
{
    public Guid HolidayId { get; set; }

    public static DeleteHolidayCommand Create(Guid holidayId)
    {
        return new DeleteHolidayCommand
        {
            HolidayId = holidayId
        };
    }
}
