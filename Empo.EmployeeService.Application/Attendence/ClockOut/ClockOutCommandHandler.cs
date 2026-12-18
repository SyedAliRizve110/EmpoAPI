using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Attendence.ClockOut;

public class ClockOutCommandHandler : ICommandHandler<ClockOutCommand, EmployeeDto>
{
    public IAttendanceService _service { get; }
    private readonly IUserContextService _userContext;
    public ClockOutCommandHandler(IAttendanceService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }

    public async Task<EmployeeDto> Handle(ClockOutCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        OwnershipGuard.EnsureSelf(_userContext, request.EmployeeId);

        var today = DateTime.Today;
        if (today.DayOfWeek == DayOfWeek.Saturday || today.DayOfWeek == DayOfWeek.Sunday)
        {
            throw new BadRequestException("Clock-out is only allowed on weekdays (Monday to Friday).");
        }

        var sessoion = await _service.GetOpenSession(request.EmployeeId);
        if (sessoion == null)
        {
            throw new InvalidOperationAppException("No active Session found");
        }
        else
        {
            var _updateSession = await UpdateSession(sessoion, request);
            var empId = await _service.ClockOut(_updateSession);
            return new EmployeeDto { Id = empId };

        }
    }

    public async Task<EmployeeAttendanceModel> UpdateSession(EmployeeAttendanceModel model, ClockOutRequest request)
    {
        model.ClockOutIP = request.ClockOutIP;
        model.ClockOutDevice = request.ClockOutDevice;
        model.ClockOutLatitude = request.Latitude;
        model.ClockOutLongitude = request.Longitude;
        model.Status = Enums.AttendanceSessionStatus.InActive;
        model.ClockOutTime = TimeOnly.FromDateTime(DateTime.UtcNow);

        var totalhours = CalculateWorkingHours(model.ClockInTime, model.ClockOutTime);

        model.WorkedHours = totalhours;
        return model;
    }
    public static double CalculateWorkingHours(TimeOnly clockIn, TimeOnly clockOut)
    {
        TimeSpan duration = clockOut - clockIn;
        if (duration < TimeSpan.Zero)
        {
            duration = duration.Add(TimeSpan.FromHours(24));
        }

        var hours = Math.Round(duration.TotalHours, 1);
        return hours;
    }
}
