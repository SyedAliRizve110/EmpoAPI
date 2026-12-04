using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;

namespace Empo.EmployeeService.Application.Leaves.Holiday.DeleteHoliday;

public class DeleteHolidayCommandHandler : ICommandHandler<DeleteHolidayCommand, bool>
{
    private readonly IHolidayService _service;

    public DeleteHolidayCommandHandler(IHolidayService service)
    {
        _service = service;
    }

    public async Task<bool> Handle(DeleteHolidayCommand command, CancellationToken cancellationToken)
    {
        if (command.HolidayId == Guid.Empty)
        {
            throw new BadRequestException("Holiday Id is required.");
        }

        var holiday = await _service.GetByIdAsync(command.HolidayId);
        if (holiday == null)
        {
            throw new NotFoundException("Holiday", command.HolidayId);
        }

        var today = DateOnly.FromDateTime(DateTime.Today);
        if (holiday.Date < today)
        {
            throw new BadRequestException("Cannot delete a holiday that has already passed.");
        }

        return await _service.DeleteAsync(command.HolidayId);
    }
}
