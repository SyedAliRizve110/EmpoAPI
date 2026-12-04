using Empo.BuildingBlocks.Application.Configuration;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.PasswordGenerator;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Interface;

namespace Empo.EmployeeService.Application.AuthService.CreateUser;

public class CreateUserCommandHandler : ICommandHandler<CreateUserCommand, Guid>
{
    private readonly IUserService _userService;
    private readonly IRoleService _roleService;
    private readonly IEmployeeService _employeeService;
    private readonly IPasswordHasherService _passwordHasher;

    public CreateUserCommandHandler(
        IUserService userService,
        IRoleService roleService,
        IEmployeeService employeeService,
        IPasswordHasherService passwordHasher)
    {
        _userService = userService;
        _roleService = roleService;
        _employeeService = employeeService;
        _passwordHasher = passwordHasher;
    }

    public async Task<Guid> Handle(CreateUserCommand command, CancellationToken cancellationToken)
    {
        var request = command.Request;
        if (request == null)
        {
            throw new BadRequestException("User details are required.");
        }

        if (request.EmployeeId == Guid.Empty)
        {
            throw new BadRequestException("EmployeeId is required.");
        }

        if (string.IsNullOrWhiteSpace(request.Email))
        {
            throw new BadRequestException("Email is required.");
        }

        if (!await _employeeService.IsEmployeeExist(request.EmployeeId))
        {
            throw new NotFoundException("Employee", request.EmployeeId);
        }

        if (await _userService.IsUserExistByEmployeeIdAsync(request.EmployeeId))
        {
            throw new AlreadyExistsException("User", "employeeId", request.EmployeeId);
        }

        if (await _userService.GetByEmailAsync(request.Email) != null)
        {
            throw new AlreadyExistsException("User", "email", request.Email);
        }

        var roleId = request.RoleId ?? Constants.EmployeeRoleId;
        var role = await _roleService.GetAsync(roleId);
        if (role == null)
        {
            throw new NotFoundException("Role", roleId);
        }

        var temporaryPassword = await RandomPasswordGenerator.RandomPassword();
        var passwordHash = _passwordHasher.HashPassword(temporaryPassword);

        var userModel = new UserModel
        {
            EmployeeId = request.EmployeeId,
            RoleId = roleId,
            UserName = string.IsNullOrWhiteSpace(request.UserName) ? request.Email : request.UserName,
            Email = request.Email,
            PasswordHash = passwordHash,
            PhoneNumber = request.PhoneNumber,
            EmailConfirmed = false,
            PhoneNumberConfirmed = false,
            IsActive = true
        };

        var userId = await _userService.CreateUserAsync(userModel);

        // TODO: Integrate notification service to send temporaryPassword to userModel.Email and userModel.PhoneNumber

        return userId;
    }
}
