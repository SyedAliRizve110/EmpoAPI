using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.Holiday.CreateHoliday;

public class CreateHolidayCommandHandler : ICommandHandler<CreateHolidayCommand, List<HolidayDto>>
{
    private readonly IHolidayService _service;

    public CreateHolidayCommandHandler(IHolidayService service)
    {
        _service = service;
    }

    public async Task<List<HolidayDto>> Handle(CreateHolidayCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request?.Holidays == null || request.Holidays.Count == 0)
        {
            throw new BadRequestException("At least one holiday is required.");
        }

        var today = DateOnly.FromDateTime(DateTime.Today);

        foreach (var item in request.Holidays)
        {
            if (string.IsNullOrWhiteSpace(item.Name))
            {
                throw new BadRequestException("Holiday name is required.");
            }

            if (item.Date < today)
            {
                throw new BadRequestException($"Cannot create holiday '{item.Name}' in the past ({item.Date:yyyy-MM-dd}).");
            }
        }

        var hasDuplicatesInRequest = request.Holidays
            .GroupBy(h => new { Name = h.Name.Trim().ToLowerInvariant(), h.Date })
            .Any(g => g.Count() > 1);

        if (hasDuplicatesInRequest)
        {
            throw new BadRequestException("Duplicate holiday entries found in the request.");
        }

        if (await _service.IsAnyHolidayDuplicateAsync(request.Holidays))
        {
            throw new AlreadyExistsException("One or more holidays already exist for the specified name and date.");
        }

        return await _service.AddRangeAsync(request);
    }
}
