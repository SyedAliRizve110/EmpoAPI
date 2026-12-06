using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Common;

namespace Empo.EmployeeService.Application.EmployeeWorkHistory.GetEmployeeWorkHistory
{
    public class GetEmployeeWorkHistoryQueryHandler : IQueryHandler<GetEmployeeWorkHistoryQuery, List<EmployeeWorkHistoryModel>>
    {
        public IEmployeeWorkHistoryService _service { get; }
        private readonly IUserContextService _userContext;

        public GetEmployeeWorkHistoryQueryHandler(IEmployeeWorkHistoryService service, IUserContextService userContext)
        {
            _service = service;
            _userContext = userContext;
        }

        public async Task<List<EmployeeWorkHistoryModel>> Handle(GetEmployeeWorkHistoryQuery request, CancellationToken cancellationToken)
        {
            OwnershipGuard.EnsureSelfOrPermission(_userContext, request._employeeId, EmployeePermissions.EmployeeWorkHistoryManageAny);

            var workHistory = await _service.GetEmployeeWorkHistoryList(request._employeeId);
            return workHistory;
        }
    }
}
