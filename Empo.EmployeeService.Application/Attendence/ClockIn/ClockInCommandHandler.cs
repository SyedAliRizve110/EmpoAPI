using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Application.Attendence.ServiceInterface;
using Empo.EmployeeService.Application.Common;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Attendence.ClockIn;

public class ClockInCommandHandler : ICommandHandler<ClockInCommand, EmployeeDto>
{
    public IAttendanceService _service { get; }
    private readonly IUserContextService _userContext;
    public ClockInCommandHandler(IAttendanceService service, IUserContextService userContext)
    {
        _service = service;
        _userContext = userContext;
    }
    public async Task<EmployeeDto> Handle(ClockInCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        OwnershipGuard.EnsureSelf(_userContext, request.EmployeeId);

        var today = DateTime.Today;
        if (today.DayOfWeek == DayOfWeek.Saturday || today.DayOfWeek == DayOfWeek.Sunday)
        {
            throw new BadRequestException("Clock-in is only allowed on weekdays (Monday to Friday).");
        }

        var ifOpenSession = await _service.CheckAnyOpenSession(request.EmployeeId);
        if (!ifOpenSession)
        {
            var session = await AddClockInSession(request);
            var empId = await _service.ClockIn(session);
            return new EmployeeDto { Id = empId };
        }
        else
        {
            throw new ConflictException("Session is already active.");
        }
    }

    public async Task<EmployeeAttendanceModel> AddClockInSession(ClockInRequest request)
    {
        var session = new EmployeeAttendanceModel()
        {
            EmployeeId = request.EmployeeId,
            ClockInDevice = request.ClockInDevice,
            ClockInIP = request.ClockInIP,
            ClockInLatitude = request.Latitude,
            ClockInLongitude = request.Longitude,
            Date = DateOnly.FromDateTime(DateTime.Today),
            ClockInTime = TimeOnly.FromDateTime(DateTime.UtcNow),
            Status = Enums.AttendanceSessionStatus.Active
        };
        return session;
    }
}
