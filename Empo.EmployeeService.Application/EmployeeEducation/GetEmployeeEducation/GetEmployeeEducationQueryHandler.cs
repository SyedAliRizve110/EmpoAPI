using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;

namespace Empo.EmployeeService.Application.EmployeeEducation.GetEmployeeEducation;

public class GetEmployeeEducationQueryHandler : IQueryHandler<GetEmployeeEducationQuery, List<EmployeeEducationModel>>
{
    public IEmployeeEducationService _service { get; }
    private readonly IUserContextService _userContext;

    public GetEmployeeEducationQueryHandler(IEmployeeEducationService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<List<EmployeeEducationModel>> Handle(GetEmployeeEducationQuery request, CancellationToken cancellationToken)
    {
        OwnershipGuard.EnsureSelfOrPermission(_userContext, request._employeeId, EmployeePermissions.EmployeeEducationManageAny);

        var education = await _service.GetEmployeeEducationList(request._employeeId);
        return education;
    }
}
