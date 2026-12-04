namespace Empo.EmployeeService.Application.AuthService.Intrfaces;

public interface IUserService
{
    Task<UserModel?> GetByEmailAsync(string email);
    Task<bool> IsUserExistByEmployeeIdAsync(Guid employeeId);
    Task<Guid> CreateUserAsync(UserModel user);
    Task AddRefreshTokwnAsync(RefreshTokenModel refreshTokn);
    Task SaveChangesAsync();
    Task<bool> UpdatePasswordAsync(string email, string HashedPassword);
}
