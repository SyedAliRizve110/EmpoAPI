using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService;
using Empo.EmployeeService.Application.AuthService.CreateUser;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Models;
using MediatR;

namespace Empo.EmployeeService.Application.Employees.CreateEmployee;

public class CreateEmployeeCommandHandler : ICommandHandler<CreateEmployeeCommand, EmployeeDto>
{
    public IEmployeeService _service { get; }
    private readonly IMediator _mediator;

    public CreateEmployeeCommandHandler(IEmployeeService service, IMediator mediator)
    {
        _service = service;
        _mediator = mediator;
    }

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        var isExist = await _service.IsEmployeeEmailExistsAsync(request.Email);
        if (isExist)
        {
            throw new AlreadyExistsException("Employee", "email", request.Email);
        }

        var empId = await _service.AddEmployee(request);

        await _mediator.Send(CreateUserCommand.Create(new UserModel
        {
            EmployeeId = empId,
            Email = request.Email,
            UserName = request.Email,
            PhoneNumber = request.Phone?.Number
        }), cancellationToken);

        return new EmployeeDto { Id = empId };
    }
}
