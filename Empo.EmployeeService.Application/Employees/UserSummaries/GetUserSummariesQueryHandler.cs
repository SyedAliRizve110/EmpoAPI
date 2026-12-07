using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Employees.UserSummaries;

public class GetUserSummariesQueryHandler : IQueryHandler<GetUserSummariesQuery, List<UserSummaryModel>>
{
    private readonly IEmployeeService _employeeService;

    public GetUserSummariesQueryHandler(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public Task<List<UserSummaryModel>> Handle(GetUserSummariesQuery request, CancellationToken cancellationToken)
    {
        return _employeeService.GetUserSummariesAsync(request.UserIds);
    }
}
