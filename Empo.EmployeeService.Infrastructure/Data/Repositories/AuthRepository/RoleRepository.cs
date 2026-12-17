using AutoMapper;
using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Data;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.AuthService.Permission.PermissionList;
using Empo.EmployeeService.Application.AuthService.Role.AssignRolePermission;
using Empo.EmployeeService.Application.AuthService.Role.AssignUserRole;
using Empo.EmployeeService.Application.AuthService.Role.CreateRole;
using Empo.EmployeeService.Application.AuthService.Role.GetRoleDetails;
using Empo.EmployeeService.Application.AuthService.Role.RevokePermission;
using Empo.EmployeeService.Application.AuthService.Role.RoleList;
using Empo.EmployeeService.Application.AuthService.Role.RoleStatus;
using Empo.EmployeeService.Application.AuthService.Role.UpdateRole;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.AuthRepository;

public class RoleRepository : IRoleService
{
    private readonly IMapper _mapper;
    private readonly EmployeeContext _dbContext;
    public RoleRepository(IMapper mapper, EmployeeContext dbContext)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }
    public async Task<Guid> AddAsync(CreateRoleRequest request)
    {
        var roleEntity = _mapper.Map<RoleEntity>(request);
        roleEntity.IsActive = true;
        await _dbContext.AddAsync(roleEntity);
        await _dbContext.SaveChangesAsync();
        return roleEntity.Id;
    }

    public async Task<Guid> AssignPermission(AssignRolePermissionRequest request)
    {
        var permissionIdList = request.PermissionId;
        foreach (var permissionId in permissionIdList)
        {
            var exist = await _dbContext.Role_Permission.AnyAsync(rp =>
            rp.RoleId == request.RoleId && rp.PermissionId == permissionId);
            if (exist) continue;
            _dbContext.Role_Permission.Add(new Role_PermissionEntity
            {
                RoleId = request.RoleId,
                PermissionId = permissionId,
                CreatedBy = Constants.AdminUserId,
                DateCreated = DateTime.UtcNow
            });
        }
        await _dbContext.SaveChangesAsync();
        return request.RoleId;
    }

    public async Task<Guid> AssignUserRole(AssignUserRoleRequest request)
    {
        var user = await _dbContext.User.FindAsync(request.UserId);
        user.RoleId = request.RoleId;
        await _dbContext.SaveChangesAsync();
        return request.RoleId;
    }

    public async Task<GetRoleDetailResponse> GetAsync(Guid id)
    {
        return (await _dbContext.Role
            .AsNoTracking()
            .Where(e => e.Id == id)
            .Select(e => new GetRoleDetailResponse
            {
                Id = e.Id,
                Name = e.Name,
                Description = e.Description,
                IsActive = e.IsActive,
                Permissions = e.Role_Permission
                    .Select(rp => new PermissionResponseModel
                    {
                        Id = rp.Permission.Id,
                        Name = rp.Permission.Name,
                        Description = rp.Permission.Description,
                        IsActive = rp.Permission.IsActive
                    })
                    .OrderBy(p => p.Name)
                    .ToList()
            })
            .FirstOrDefaultAsync())!;
    }

    public async Task<bool> HasRoleAssigned(Guid id)
    {
        var hasUsers = await _dbContext.User.AnyAsync(u => u.RoleId == id);
        return hasUsers;
    }

    public async Task<RoleListResponse> ListAsync(RoleListRequest request)
    {
        var query = _dbContext.Role
            .AsNoTracking()
            .Where(d => d.IsActive == request.isActive);

        if (!string.IsNullOrWhiteSpace(request.search))
        {
            string likeSearch = $"%{request.search.Trim()}%";
            query = query.Where(d =>
                EF.Functions.Like(d.Name, likeSearch) ||
                EF.Functions.Like(d.Description, likeSearch));
        }

        var totalRecords = await query.CountAsync();
        var collection = await query
            .OrderBy(d => d.Name)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(d => new RoleResponseModel
            {
                Id = d.Id,
                Name = d.Name,
                Description = d.Description,
                IsActive = d.IsActive
            })
            .ToListAsync();

        return new RoleListResponse
        {
            Collection = collection,
            TotalRecords = totalRecords
        };
    }

    public async Task<Guid> RevokePermission(RevokePermissionRequest request)
    {
        var link = await _dbContext.Role_Permission
            .FirstOrDefaultAsync(rp => rp.RoleId == request.RoleId &&
            rp.PermissionId == request.PermissionId);
        if (link == null) return Guid.Empty;
        _dbContext.Role_Permission.Remove(link);
        await _dbContext.SaveChangesAsync();
        return link.RoleId;
    }

    public async Task<Guid> UpdateAsync(UpdateRoleRequest request)
    {
        var roleEntity = await _dbContext.Role.FirstOrDefaultAsync(e => e.Id == request.Id);
        if (roleEntity == null)
            throw new NotFoundException("Role", request.Id);

        roleEntity.Name = request.Name;
        roleEntity.Description = request.Description;
        roleEntity.IsActive = request.IsActive;
        await _dbContext.SaveChangesAsync();
        return roleEntity.Id;
    }

    public async Task<Guid> SyncPermissionsAsync(Guid roleId, List<Guid> permissionIds)
    {
        var roleExists = await _dbContext.Role.AsNoTracking().AnyAsync(r => r.Id == roleId);
        if (!roleExists)
            throw new NotFoundException("Role", roleId);

        var desiredIds = permissionIds?
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList() ?? new List<Guid>();

        if (desiredIds.Count > 0)
        {
            var validCount = await _dbContext.Permission
                .AsNoTracking()
                .CountAsync(p => desiredIds.Contains(p.Id));
            if (validCount != desiredIds.Count)
                throw new BadRequestException("One or more permission IDs do not exist.");
        }

        var existing = await _dbContext.Role_Permission
            .Where(rp => rp.RoleId == roleId)
            .ToListAsync();

        var desiredSet = desiredIds.ToHashSet();
        var existingSet = existing.Select(rp => rp.PermissionId).ToHashSet();

        var toRemove = existing.Where(rp => !desiredSet.Contains(rp.PermissionId)).ToList();
        if (toRemove.Count > 0)
            _dbContext.Role_Permission.RemoveRange(toRemove);

        var toAdd = desiredIds
            .Where(pid => !existingSet.Contains(pid))
            .Select(pid => new Role_PermissionEntity
            {
                RoleId = roleId,
                PermissionId = pid,
                CreatedBy = Constants.AdminUserId,
                DateCreated = DateTime.UtcNow
            })
            .ToList();
        if (toAdd.Count > 0)
            await _dbContext.Role_Permission.AddRangeAsync(toAdd);

        await _dbContext.SaveChangesAsync();
        return roleId;
    }

    public async Task<Guid> UpdateStatusAsync(RoleStatusRequest request)
    {
        var role = await _dbContext.Role.FirstOrDefaultAsync(r => r.Id == request.Id);
        role.IsActive = request.IsActive;
        _dbContext.Role.Update(role);
        await _dbContext.SaveChangesAsync();
        return role.Id;
    }

    public async Task<Guid?> GetDefaultEmployeeRoleIdAsync()
    {
        return await _dbContext.Role
            .AsNoTracking()
            .Where(r => r.IsActive && r.Name == "Employee")
            .Select(r => (Guid?)r.Id)
            .FirstOrDefaultAsync();
    }
}
