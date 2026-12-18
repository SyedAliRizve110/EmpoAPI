using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.EmployeeService.Application.AuthService;
using Empo.EmployeeService.Application.AuthService.CreateUser;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Models;
using MediatR;

namespace Empo.EmployeeService.Application.Employees.CreateEmployee;

public class CreateEmployeeCommandHandler : ICommandHandler<CreateEmployeeCommand, EmployeeDto>
{
    public IEmployeeService _service { get; }
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;
    private readonly IMediator _mediator;

    public CreateEmployeeCommandHandler(
        IEmployeeService service,
        IUserService userService,
        IRoleService roleService,
        IMediator mediator)
    {
        _service = service;
        _userService = userService;
        _roleService = roleService;
        _mediator = mediator;
    }

    public async Task<EmployeeDto> Handle(CreateEmployeeCommand command, CancellationToken cancellationToken)
    {
        var request = command._request;
        if (request == null)
            throw new BadRequestException("Employee details are required.");

        var normalizedEmail = (request.Email ?? string.Empty).Trim().ToLowerInvariant();
        if (string.IsNullOrWhiteSpace(normalizedEmail))
            throw new BadRequestException("Email is required.");

        request.FirstName = (request.FirstName ?? string.Empty).Trim();
        request.LastName = (request.LastName ?? string.Empty).Trim();
        request.Email = normalizedEmail;

        if (request.RoleId == Guid.Empty)
            throw new BadRequestException("RoleId is required.");

        if (await _service.IsEmployeeEmailExistsAsync(normalizedEmail))
            throw new AlreadyExistsException("Employee", "email", normalizedEmail);

        if (await _userService.GetByEmailAsync(normalizedEmail) != null)
            throw new AlreadyExistsException("User", "email", normalizedEmail);

        var role = await _roleService.GetAsync(request.RoleId);
        if (role == null)
            throw new NotFoundException("Role", request.RoleId);
        if (!role.IsActive)
            throw new BadRequestException("Selected role is inactive.");

        var empId = await _service.AddEmployee(request);

        await _mediator.Send(CreateUserCommand.Create(new UserModel
        {
            EmployeeId = empId,
            RoleId = request.RoleId,
            Email = normalizedEmail,
            UserName = normalizedEmail,
            PhoneNumber = request.Phone?.Number
        }), cancellationToken);

        return new EmployeeDto { Id = empId };
    }
}
