using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.Models;

namespace Empo.EmployeeService.Application.Leaves.Holiday.UpdateHoliday;

public class UpdateHolidayCommandHandler : ICommandHandler<UpdateHolidayCommand, HolidayDto>
{
    private readonly IHolidayService _service;

    public UpdateHolidayCommandHandler(IHolidayService service)
    {
        _service = service;
    }

    public async Task<HolidayDto> Handle(UpdateHolidayCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request.Id == Guid.Empty)
        {
            throw new BadRequestException("Holiday Id is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Name))
        {
            throw new BadRequestException("Holiday name is required.");
        }

        var existing = await _service.GetByIdAsync(request.Id);
        if (existing == null)
        {
            throw new NotFoundException("Holiday", request.Id);
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (existing.Date < today)
        {
            throw new BadRequestException("Cannot update a holiday that has already passed.");
        }

        if (request.Date < today)
        {
            throw new BadRequestException($"Cannot set holiday date in the past ({request.Date:yyyy-MM-dd}).");
        }

        if (await _service.IsHolidayDuplicateAsync(request.Name, request.Date, request.Id))
        {
            throw new AlreadyExistsException("Holiday", "name/date", $"{request.Name} ({request.Date:yyyy-MM-dd})");
        }

        return await _service.UpdateAsync(request);
    }
}
