using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.EmployeeEducation.CreateEmployeeEducation;

public class CreateEmployeeEducationCommandHandler : ICommandHandler<CreateEmployeeEducationCommand, EmployeeEducationDto>
{
    public IEmployeeEducationService _service { get; }
    private readonly IUserContextService _userContext;

    public CreateEmployeeEducationCommandHandler(IEmployeeEducationService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeEducationDto> Handle(CreateEmployeeEducationCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        if (request?.Education == null || request.Education.Count == 0)
            throw new BadRequestException("At least one education record is required.");

        foreach (var item in request.Education)
            OwnershipGuard.EnsureSelfOrPermission(_userContext, item.EmployeeId, EmployeePermissions.EmployeeEducationManageAny);

        var education = await _service.AddEmployeeEducation(request);
        return new EmployeeEducationDto { Id = education };
    }
}
