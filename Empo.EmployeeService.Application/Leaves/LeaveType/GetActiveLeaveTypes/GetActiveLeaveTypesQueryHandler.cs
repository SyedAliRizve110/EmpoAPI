using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Leaves.LeaveType.GetActiveLeaveTypes;

public class GetActiveLeaveTypesQueryHandler : IQueryHandler<GetActiveLeaveTypesQuery, List<LeaveTypeRequestModel>>
{
    private readonly ILeaveTypeService _service;

    public GetActiveLeaveTypesQueryHandler(ILeaveTypeService service)
    {
        _service = service;
    }

    public async Task<List<LeaveTypeRequestModel>> Handle(GetActiveLeaveTypesQuery query, CancellationToken cancellationToken)
    {
        return await _service.GetActiveAsync();
    }
}
