using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.EmployeeEducation.UpdateEmployeeEducation
{
    public class UpdateEmployeeEducationCommandHandler : ICommandHandler<UpdateEmployeeEducationCommand, EmployeeEducationDto>
    {
        public IEmployeeEducationService _service { get; }
        private readonly IUserContextService _userContext;

        public UpdateEmployeeEducationCommandHandler(IEmployeeEducationService service, IUserContextService userContext)
        {
            _service = service;
            _userContext = userContext;
        }

        public async Task<EmployeeEducationDto> Handle(UpdateEmployeeEducationCommand command, CancellationToken cancellationToken)
        {
            var request = command._request;
            var existing = await _service.GetEmployeeEducationById(request.Id);
            if (existing == null)
            {
                throw new NotFoundException("Education", request.EmployeeId);
            }
            else
            {
                OwnershipGuard.EnsureSelfOrPermission(_userContext, existing.EmployeeId, EmployeePermissions.EmployeeEducationManageAny);
                var updated = await _service.UpdateEmployeeEducation(request);
                return new EmployeeEducationDto { Id = updated };
            }
        }
    }
}
