using Empo.EmployeeService.Application.AuthService.GetUserList;

namespace Empo.EmployeeService.Application.AuthService.Intrfaces;

public interface IUserService
{
    Task<UserModel?> GetByIdAsync(Guid userId);
    Task<UserModel?> GetByEmailAsync(string email);
    Task<bool> IsUserExistByEmployeeIdAsync(Guid employeeId);
    Task<Guid> CreateUserAsync(UserModel user);
    Task<bool> DeleteUserAsync(Guid userId);
    Task AddRefreshTokwnAsync(RefreshTokenModel refreshTokn);
    Task<RefreshTokenModel?> GetRefreshTokenAsync(string token);
    Task RemoveRefreshTokenAsync(Guid tokenId);
    Task RevokeRefreshTokensAsync(Guid userId, string? refreshToken = null);
    Task SaveChangesAsync();
    Task<bool> UpdatePasswordAsync(string email, string HashedPassword);
    Task<UserListResponse> ListUsersAsync(UserListRequest request);
    Task<bool> UpdateUserStatusAsync(Guid userId, bool isActive);
}
