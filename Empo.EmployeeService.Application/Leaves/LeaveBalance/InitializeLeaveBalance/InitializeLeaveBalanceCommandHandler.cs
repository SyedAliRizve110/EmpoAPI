using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Branch.ServiceInterface;
using Empo.EmployeeService.Application.Department.ServiceInterface;
using Empo.EmployeeService.Application.Leaves.LeaveType;

namespace Empo.EmployeeService.Application.Leaves.LeaveBalance.InitializeLeaveBalance;

public class InitializeLeaveBalanceCommandHandler : ICommandHandler<InitializeLeaveBalanceCommand, InitializeLeaveBalanceResponse>
{
    private readonly ILeaveBalanceService _service;
    private readonly IDepartmentService _deptService;
    private readonly IBranchService _branchService;
    private readonly ILeaveTypeService _leaveTypeService;

    public InitializeLeaveBalanceCommandHandler(
        ILeaveBalanceService service,
        IDepartmentService deptService,
        IBranchService branchService,
        ILeaveTypeService leaveTypeService)
    {
        _service = service;
        _deptService = deptService;
        _branchService = branchService;
        _leaveTypeService = leaveTypeService;
    }

    public async Task<InitializeLeaveBalanceResponse> Handle(InitializeLeaveBalanceCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request.Year < 2000 || request.Year > 2100)
        {
            throw new BadRequestException("Year must be between 2000 and 2100.");
        }

        if (await _service.IsYearInitializedAsync(request.Year))
        {
            throw new AlreadyExistsException($"Leave balances for year {request.Year} have already been initialized. Use AddLeaveBalance to add individual balances.");
        }

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
        {
            var dept = await _deptService.GetDepartmentDetails(request.DepartmentId.Value);
            if (dept == null)
            {
                throw new NotFoundException("Department", request.DepartmentId.Value);
            }
        }

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
        {
            if (!await _branchService.IsBranchExist(request.BranchId.Value))
            {
                throw new NotFoundException("Branch", request.BranchId.Value);
            }
        }

        if (request.LeaveTypeIds != null && request.LeaveTypeIds.Count > 0)
        {
            foreach (var leaveTypeId in request.LeaveTypeIds.Distinct())
            {
                if (!await _leaveTypeService.IsLeaveTypeExistAsync(leaveTypeId))
                {
                    throw new NotFoundException("LeaveType", leaveTypeId);
                }
            }
        }

        return await _service.InitializeYearBalancesAsync(request);
    }
}
