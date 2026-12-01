using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetLeaveRequestHistory;

public class GetLeaveRequestHistoryQueryHandler : IQueryHandler<GetLeaveRequestHistoryQuery, List<LeaveRequestModel>>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;

    public GetLeaveRequestHistoryQueryHandler(ILeaveRequestService service, IEmployeeService empService)
    {
        _service = service;
        _empService = empService;
    }

    public async Task<List<LeaveRequestModel>> Handle(GetLeaveRequestHistoryQuery query, CancellationToken cancellationToken)
    {
        if (!await _empService.IsEmployeeExist(query.EmployeeId))
        {
            throw new NotFoundException("Employee", query.EmployeeId);
        }
        return await _service.GetHistoryByEmployeeIdAsync(query.EmployeeId, query.Year);
    }
}
