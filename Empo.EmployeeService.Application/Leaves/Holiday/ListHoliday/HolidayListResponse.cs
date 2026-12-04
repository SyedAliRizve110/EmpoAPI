namespace Empo.EmployeeService.Application.Leaves.Holiday.ListHoliday;

public class HolidayListResponse
{
    public List<HolidayModel> Collection { get; set; } = new();
    public int TotalRecords { get; set; }
}
