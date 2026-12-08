using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Application.Contracts;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;

namespace Empo.EmployeeService.Application.Leaves.Holiday.InitializeHolidays;

public class InitializeHolidaysCommandHandler : ICommandHandler<InitializeHolidaysCommand, InitializeHolidaysResponse>
{
    private readonly IHolidayService _holidayService;

    public InitializeHolidaysCommandHandler(IHolidayService holidayService)
    {
        _holidayService = holidayService;
    }

    public async Task<InitializeHolidaysResponse> Handle(InitializeHolidaysCommand request, CancellationToken cancellationToken)
    {
        if (request.Year < 2000 || request.Year > 2100)
            throw new BadRequestException("Year must be between 2000 and 2100.");

        if (await _holidayService.HasHolidaysForYearAsync(request.Year))
            throw new AlreadyExistsException("Holiday", "Year", request.Year);

        return await _holidayService.InitializeYearAsync(request.Year);
    }
}
