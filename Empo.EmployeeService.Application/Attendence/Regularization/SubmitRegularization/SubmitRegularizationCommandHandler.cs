using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.Regularization.Models;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Enums;

namespace Empo.EmployeeService.Application.Attendence.Regularization.SubmitRegularization;

public class SubmitRegularizationCommandHandler : ICommandHandler<SubmitRegularizationCommand, AttendanceRegularizationModel>
{
    private readonly IRegularizationService _regularizationService;
    private readonly IUserContextService _userContext;

    public SubmitRegularizationCommandHandler(IRegularizationService regularizationService, IUserContextService userContext)
    {
        _regularizationService = regularizationService;
        _userContext = userContext;
    }

    public async Task<AttendanceRegularizationModel> Handle(SubmitRegularizationCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;

        var targetEmployeeId = (request.EmployeeId == Guid.Empty ? null : request.EmployeeId)
            ?? _userContext.GetEmployeeId()
            ?? throw new BadRequestException("EmployeeId is required.");

        OwnershipGuard.EnsureSelfOrPermission(_userContext, targetEmployeeId, EmployeePermissions.AttendanceManage);

        if (request.ClockOutTime <= request.ClockInTime)
            throw new BadRequestException("Clock-out time must be later than clock-in time.");

        if (request.Date.DayOfWeek is DayOfWeek.Saturday or DayOfWeek.Sunday)
            throw new BadRequestException("Regularization is only allowed on weekdays (Monday to Friday).");

        var attendanceId = request.AttendanceId == Guid.Empty ? null : request.AttendanceId;

        var validation = await _regularizationService.GetRegularizationValidationContextAsync(
            targetEmployeeId,
            attendanceId,
            request.Date,
            cancellationToken);

        if (!validation.EmployeeExists)
            throw new NotFoundException("Employee", targetEmployeeId);

        if (attendanceId.HasValue)
        {
            if (validation.TargetAttendance == null || validation.TargetAttendance.EmployeeId != targetEmployeeId)
                throw new NotFoundException("Attendance", attendanceId.Value);

            if (validation.TargetAttendance.Date != request.Date)
                throw new BadRequestException("Regularization date must match the selected attendance session date.");

            if (validation.TargetAttendance.Status == AttendanceSessionStatus.Active
                && validation.TargetAttendance.Date == validation.TenantToday)
            {
                throw new BadRequestException("Please clock out of your active today session instead of submitting regularization.");
            }
        }

        if (request.Date > validation.TenantToday)
            throw new BadRequestException("Cannot regularize attendance for a future date.");

        if (validation.EmployeeStartDate.HasValue && request.Date < validation.EmployeeStartDate.Value)
            throw new BadRequestException("Cannot regularize attendance before your joining date.");

        if (validation.HasApprovedFullDayLeaveOnDate)
            throw new BadRequestException("Cannot regularize attendance on an approved full-day leave date.");

        if (validation.HasPendingRegularizationOnDate)
            throw new ConflictException("A regularization request is already pending for this date.");

        return await _regularizationService.CreateRegularizationAsync(new CreateRegularizationModel
        {
            EmployeeId = targetEmployeeId,
            AttendanceId = attendanceId,
            Date = request.Date,
            RequestedClockInTime = request.ClockInTime,
            RequestedClockOutTime = request.ClockOutTime,
            Reason = request.Reason.Trim()
        }, cancellationToken);
    }
}
