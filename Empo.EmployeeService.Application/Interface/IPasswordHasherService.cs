using Empo.EmployeeService.Application.AuthService;

namespace Empo.EmployeeService.Application.Interface;

public interface IPasswordHasherService
{
    string HashPassword(string password);
    Task<string> HashPassword(string emailId, string password);
    Task<bool> VerifyPassword(UserModel _user, string hashedPassword, string providedPassword);
}
