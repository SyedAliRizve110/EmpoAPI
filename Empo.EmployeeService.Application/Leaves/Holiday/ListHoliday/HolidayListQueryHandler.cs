using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.Holiday.ListHoliday;

public class HolidayListQueryHandler : IQueryHandler<HolidayListQuery, HolidayListResponse>
{
    private readonly IHolidayService _service;

    public HolidayListQueryHandler(IHolidayService service)
    {
        _service = service;
    }

    public async Task<HolidayListResponse> Handle(HolidayListQuery query, CancellationToken cancellationToken)
    {
        return await _service.ListAsync(query.Request);
    }
}
