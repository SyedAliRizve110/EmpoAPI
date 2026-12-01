using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetUpcomingLeaveRequests;

public class GetUpcomingLeaveRequestsQueryHandler : IQueryHandler<GetUpcomingLeaveRequestsQuery, List<LeaveRequestModel>>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;

    public GetUpcomingLeaveRequestsQueryHandler(ILeaveRequestService service, IEmployeeService empService)
    {
        _service = service;
        _empService = empService;
    }

    public async Task<List<LeaveRequestModel>> Handle(GetUpcomingLeaveRequestsQuery query, CancellationToken cancellationToken)
    {
        if (!await _empService.IsEmployeeExist(query.EmployeeId))
        {
            throw new NotFoundException("Employee", query.EmployeeId);
        }
        return await _service.GetUpcomingByEmployeeIdAsync(query.EmployeeId);
    }
}
