using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.EmployeeWorkHistory.CreateEmployeeWorkHistory;

public class CreateEmployeeWorkHistoryCommandHandler : ICommandHandler<CreateEmployeeWorkHistoryCommand, EmployeeWorkHistoryDto>
{
    public IEmployeeWorkHistoryService _service { get; }
    private readonly IUserContextService _userContext;

    public CreateEmployeeWorkHistoryCommandHandler(IEmployeeWorkHistoryService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeWorkHistoryDto> Handle(CreateEmployeeWorkHistoryCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        if (request?.WorkHistory == null || request.WorkHistory.Count == 0)
            throw new BadRequestException("At least one work history record is required.");

        foreach (var item in request.WorkHistory)
            OwnershipGuard.EnsureSelfOrPermission(_userContext, item.EmployeeId, EmployeePermissions.EmployeeWorkHistoryManageAny);

        var workHistory = await _service.AddEmployeeWorkHistory(request);
        return new EmployeeWorkHistoryDto { Id = workHistory };
    }
}
