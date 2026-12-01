using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.GetManagerLeaveRequests;

public class GetManagerLeaveRequestsQueryHandler : IQueryHandler<GetManagerLeaveRequestsQuery, List<LeaveRequestModel>>
{
    private readonly ILeaveRequestService _service;
    private readonly IEmployeeService _empService;

    public GetManagerLeaveRequestsQueryHandler(ILeaveRequestService service, IEmployeeService empService)
    {
        _service = service;
        _empService = empService;
    }

    public async Task<List<LeaveRequestModel>> Handle(GetManagerLeaveRequestsQuery query, CancellationToken cancellationToken)
    {
        if (!await _empService.IsEmployeeExist(query.ManagerId))
        {
            throw new NotFoundException("Employee", query.ManagerId);
        }
        return await _service.GetByManagerIdAsync(query.ManagerId);
    }
}
