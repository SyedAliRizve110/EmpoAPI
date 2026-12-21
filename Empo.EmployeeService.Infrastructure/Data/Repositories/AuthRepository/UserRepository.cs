using AutoMapper;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.AuthService;
using Empo.EmployeeService.Application.AuthService.GetUserList;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.AuthRepository;

public class UserRepository : IUserService
{
    private readonly EmployeeContext _dbContext;
    private IMapper _mapper { get; }

    public UserRepository(EmployeeContext context, IMapper mapper)
    {
        _dbContext = context;
        _mapper = mapper;
    }
    public async Task<bool> IsUserExistByEmployeeIdAsync(Guid employeeId)
    {
        return await _dbContext.User.AnyAsync(u => u.EmployeeId == employeeId);
    }

    public async Task<Guid> CreateUserAsync(UserModel user)
    {
        var userEntity = new UserEntity
        {
            EmployeeId = user.EmployeeId,
            RoleId = user.RoleId,
            UserName = user.UserName,
            Email = user.Email,
            PasswordHash = user.PasswordHash,
            PhoneNumber = user.PhoneNumber,
            EmailConfirmed = user.EmailConfirmed,
            PhoneNumberConfirmed = user.PhoneNumberConfirmed,
            IsActive = user.IsActive
        };

        await _dbContext.User.AddAsync(userEntity);
        await _dbContext.SaveChangesAsync();
        return userEntity.Id;
    }

    public async Task<bool> DeleteUserAsync(Guid userId)
    {
        var tokens = await _dbContext.RefreshToken
            .Where(rt => rt.UserId == userId)
            .ToListAsync();
        if (tokens.Count > 0)
        {
            _dbContext.RefreshToken.RemoveRange(tokens);
        }

        var user = await _dbContext.User.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
        {
            return false;
        }

        var employeeId = user.EmployeeId;
        _dbContext.User.Remove(user);

        // Temporary test-only cleanup: also remove the linked employee so the same email can be reused.
        if (employeeId.HasValue && employeeId.Value != Constants.AdminEmployeeId)
        {
            var employee = await _dbContext.Employee.FirstOrDefaultAsync(e => e.Id == employeeId.Value);
            if (employee != null)
            {
                _dbContext.Employee.Remove(employee);
            }
        }

        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task AddRefreshTokwnAsync(RefreshTokenModel _refreshToken)
    {
        var refreshToken = _mapper.Map<RefreshTokenEntity>(_refreshToken);
        await _dbContext.RefreshToken.AddAsync(refreshToken);
    }

    public async Task<RefreshTokenModel?> GetRefreshTokenAsync(string token)
    {
        var entity = await _dbContext.RefreshToken
            .IgnoreQueryFilters()
            .Include(rt => rt.User)
                .ThenInclude(u => u.Role)
            .Include(rt => rt.User)
                .ThenInclude(u => u.Employee)
            .Include(rt => rt.User)
                .ThenInclude(u => u.Tenant)
            .AsNoTracking()
            .FirstOrDefaultAsync(rt => rt.Token == token);
        return _mapper.Map<RefreshTokenModel?>(entity);
    }

    public async Task RemoveRefreshTokenAsync(Guid tokenId)
    {
        var entity = await _dbContext.RefreshToken
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(rt => rt.Id == tokenId);
        if (entity != null)
        {
            _dbContext.RefreshToken.Remove(entity);
        }
    }

    public async Task RevokeRefreshTokensAsync(Guid userId, string? refreshToken = null)
    {
        var query = _dbContext.RefreshToken.Where(rt => rt.UserId == userId);
        if (!string.IsNullOrWhiteSpace(refreshToken))
        {
            query = query.Where(rt => rt.Token == refreshToken);
        }

        var tokens = await query.ToListAsync();
        if (tokens.Count > 0)
        {
            _dbContext.RefreshToken.RemoveRange(tokens);
            await _dbContext.SaveChangesAsync();
        }
    }

    public async Task<UserModel?> GetByIdAsync(Guid userId)
    {
        var user = await _dbContext.User
            .IgnoreQueryFilters()
            .Include(x => x.Employee)
            .Include(x => x.Role)
            .Include(x => x.Tenant)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == userId);
        return _mapper.Map<UserModel?>(user);
    }

    public async Task<UserModel?> GetByEmailAsync(string email)
    {
        var normalizedEmail = (email ?? string.Empty).Trim().ToLower();
        var user = await _dbContext.User
            .IgnoreQueryFilters()
            .Include(x => x.Employee)
            .Include(x => x.Role)
            .Include(x => x.Tenant)
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == normalizedEmail);
        var userModel = _mapper.Map<UserModel>(user);
        return userModel;
    }

    public async Task SaveChangesAsync()
    {
        await _dbContext.SaveChangesAsync();
    }

    public async Task<bool> UpdatePasswordAsync(string email, string HashedPassword)
    {
        var normalizedEmail = (email ?? string.Empty).Trim().ToLower();
        var user = await _dbContext.User
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(x => x.Email.ToLower() == normalizedEmail);

        if (user == null)
            return false;

        user.PasswordHash = HashedPassword;
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<UserListResponse> ListUsersAsync(UserListRequest request)
    {
        var query = _dbContext.User
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            string likeSearch = $"%{request.Search.Trim()}%";
            query = query.Where(u =>
                EF.Functions.Like(u.UserName, likeSearch) ||
                EF.Functions.Like(u.Email, likeSearch) ||
                (u.Employee != null && (
                    EF.Functions.Like(u.Employee.FirstName, likeSearch) ||
                    EF.Functions.Like(u.Employee.LastName, likeSearch))));
        }

        if (request.RoleId.HasValue && request.RoleId.Value != Guid.Empty)
            query = query.Where(u => u.RoleId == request.RoleId.Value);

        if (request.IsActive.HasValue)
            query = query.Where(u => u.IsActive == request.IsActive.Value);

        var totalRecords = await query.CountAsync();
        var collection = await query
            .OrderBy(u => u.UserName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(u => new UserListItemModel
            {
                UserId = u.Id,
                EmployeeId = u.EmployeeId,
                EmployeeName = u.Employee != null
                    ? (u.Employee.FirstName + " " + u.Employee.LastName).Trim()
                    : u.UserName,
                Email = u.Email,
                UserName = u.UserName,
                RoleId = u.RoleId,
                RoleName = u.Role != null ? u.Role.Name : null,
                IsActive = u.IsActive,
                IsTenantOwner = u.IsTenantOwner,
                LastLoginAt = u.LastLoginAt
            })
            .ToListAsync();

        return new UserListResponse
        {
            Collection = collection,
            TotalRecords = totalRecords
        };
    }

    public async Task<bool> UpdateUserStatusAsync(Guid userId, bool isActive)
    {
        var user = await _dbContext.User.FirstOrDefaultAsync(u => u.Id == userId);
        if (user == null)
            return false;

        if (!isActive && (user.IsTenantOwner || user.Id == Constants.AdminUserId))
            throw new Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel.ForbiddenException("The primary workspace owner account cannot be deactivated.");

        user.IsActive = isActive;

        if (!isActive)
        {
            var tokens = await _dbContext.RefreshToken
                .Where(t => t.UserId == userId)
                .ToListAsync();
            if (tokens.Count > 0)
                _dbContext.RefreshToken.RemoveRange(tokens);
        }

        await _dbContext.SaveChangesAsync();
        return true;
    }
}
