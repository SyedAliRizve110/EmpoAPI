using Empo.BuildingBlocks.Application.Contracts;
using Empo.EmployeeService.Application.Employees.ServiceInterface;

namespace Empo.EmployeeService.Application.Employees.Celebrations;

public class GetCelebrationsQueryHandler : IQueryHandler<GetCelebrationsQuery, List<CelebrationModel>>
{
    private readonly IEmployeeService _employeeService;

    public GetCelebrationsQueryHandler(IEmployeeService employeeService)
    {
        _employeeService = employeeService;
    }

    public Task<List<CelebrationModel>> Handle(GetCelebrationsQuery request, CancellationToken cancellationToken)
    {
        return _employeeService.GetCelebrationsAsync(request.Days);
    }
}
