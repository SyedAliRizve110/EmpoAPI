using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.EmployeeWorkHistory.UpdateEmployeeWorkHistory;

public class UpdateEmployeeWorkHistoryCommandHandler : ICommandHandler<UpdateEmployeeWorkHistoryCommand, EmployeeWorkHistoryDto>
{
    public IEmployeeWorkHistoryService _service { get; }
    private readonly IUserContextService _userContext;

    public UpdateEmployeeWorkHistoryCommandHandler(IEmployeeWorkHistoryService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeWorkHistoryDto> Handle(UpdateEmployeeWorkHistoryCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        var existing = await _service.GetEmployeeWorkHistoryById(request.Id);
        if (existing == null)
        {
            throw new NotFoundException("Work History", request.EmployeeId);
        }
        else
        {
            OwnershipGuard.EnsureSelfOrPermission(_userContext, existing.EmployeeId, EmployeePermissions.EmployeeWorkHistoryManageAny);
            var updated = await _service.UpdateEmployeeWorkHistory(request);
            return new EmployeeWorkHistoryDto { Id = updated };
        }
    }
}
