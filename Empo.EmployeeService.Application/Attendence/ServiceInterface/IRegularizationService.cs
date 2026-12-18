using Empo.EmployeeService.Application.Attendence.Regularization.Models;

namespace Empo.EmployeeService.Application.Attendence.ServiceInterface;

public interface IRegularizationService
{
    Task<RegularizationValidationContext> GetRegularizationValidationContextAsync(
        Guid employeeId,
        Guid? attendanceId,
        DateOnly date,
        CancellationToken cancellationToken = default);

    Task<AttendanceRegularizationModel> CreateRegularizationAsync(
        CreateRegularizationModel model,
        CancellationToken cancellationToken = default);

    Task<List<AttendanceRegularizationModel>> GetPendingRegularizationsAsync(
        Guid? managerEmployeeId,
        bool includeAllTeams,
        CancellationToken cancellationToken = default);

    Task<RegularizationApprovalDetails?> GetRegularizationApprovalDetailsAsync(
        Guid requestId,
        CancellationToken cancellationToken = default);

    Task<AttendanceRegularizationModel> ApproveRegularizationAsync(
        Guid requestId,
        Guid reviewerUserId,
        double workedHours,
        CancellationToken cancellationToken = default);

    Task<AttendanceRegularizationModel> RejectRegularizationAsync(
        Guid requestId,
        Guid reviewerUserId,
        string? rejectionReason,
        CancellationToken cancellationToken = default);
}
