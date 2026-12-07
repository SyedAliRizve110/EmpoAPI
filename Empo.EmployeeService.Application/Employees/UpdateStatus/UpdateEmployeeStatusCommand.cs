using Empo.BuildingBlocks.Application.Contracts;

namespace Empo.EmployeeService.Application.Employees.UpdateStatus;

public class UpdateEmployeeStatusCommand : CommandBase<bool>
{
    public Guid EmployeeId { get; }
    public bool IsActive { get; }

    private UpdateEmployeeStatusCommand(Guid employeeId, bool isActive)
    {
        EmployeeId = employeeId;
        IsActive = isActive;
    }

    public static UpdateEmployeeStatusCommand Create(Guid employeeId, UpdateEmployeeStatusRequest request) =>
        new(employeeId, request.IsActive);
}
