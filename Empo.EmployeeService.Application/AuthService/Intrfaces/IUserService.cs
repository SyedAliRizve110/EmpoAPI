namespace Empo.EmployeeService.Application.AuthService.Intrfaces;

public interface IUserService
{
    Task<UserModel?> GetByIdAsync(Guid userId);
    Task<UserModel?> GetByEmailAsync(string email);
    Task<bool> IsUserExistByEmployeeIdAsync(Guid employeeId);
    Task<Guid> CreateUserAsync(UserModel user);
    Task<bool> DeleteUserAsync(Guid userId);
    Task AddRefreshTokwnAsync(RefreshTokenModel refreshTokn);
    Task SaveChangesAsync();
    Task<bool> UpdatePasswordAsync(string email, string HashedPassword);
}
