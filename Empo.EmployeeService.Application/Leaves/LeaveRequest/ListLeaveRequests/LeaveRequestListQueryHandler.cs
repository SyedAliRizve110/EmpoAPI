using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;

namespace Empo.EmployeeService.Application.Leaves.LeaveRequest.ListLeaveRequests;

public class LeaveRequestListQueryHandler : IQueryHandler<LeaveRequestListQuery, LeaveRequestListResponse>
{
    private readonly ILeaveRequestService _service;

    public LeaveRequestListQueryHandler(ILeaveRequestService service)
    {
        _service = service;
    }

    public async Task<LeaveRequestListResponse> Handle(LeaveRequestListQuery query, CancellationToken cancellationToken)
    {
        var request = query.Request;
        if (request.FromDate.HasValue && request.ToDate.HasValue && request.FromDate.Value.Date > request.ToDate.Value.Date)
        {
            throw new BadRequestException("FromDate cannot be after ToDate.");
        }

        return await _service.ListAsync(request);
    }
}
