using Empo.EmployeeService.Application.Leaves.Holiday.CreateHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.InitializeHolidays;
using Empo.EmployeeService.Application.Leaves.Holiday.ListHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.UpdateHoliday;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.Holiday;

public interface IHolidayService
{
    Task<List<HolidayDto>> AddRangeAsync(CreateHolidayRequest request);
    Task<HolidayDto> UpdateAsync(UpdateHolidayRequest request);
    Task<bool> DeleteAsync(Guid id);
    Task<HolidayListResponse> ListAsync(HolidayListRequest request);
    Task<HolidayModel?> GetByIdAsync(Guid id);
    Task<bool> IsHolidayExistAsync(Guid id);
    Task<bool> IsHolidayDuplicateAsync(string name, DateOnly date, Guid? excludeId = null);
    Task<bool> IsAnyHolidayDuplicateAsync(List<CreateHolidayItemRequest> holidays);
    Task<bool> HasHolidaysForYearAsync(int year);
    Task<InitializeHolidaysResponse> InitializeYearAsync(int targetYear);
}
