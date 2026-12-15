using AutoMapper;
using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Application.AuthService.Permission.CreatePermission;
using Empo.EmployeeService.Application.AuthService.Permission.PermissionList;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.AuthRepository;

public class PermissionRepository : IPermissionService
{
    private readonly EmployeeContext _dbcontext;
    private IMapper _mapper { get; }

    public PermissionRepository(EmployeeContext dbContext, IMapper mapper)
    {
        _dbcontext = dbContext;
        _mapper = mapper;
    }

    public async Task<Guid> AddAsync(CreatePermissionRequest request)
    {
        var permissionEntity = _mapper.Map<PermissionEntity>(request);
        await _dbcontext.Permission.AddAsync(permissionEntity);
        await _dbcontext.SaveChangesAsync();
        return permissionEntity.Id;
    }

    public async Task<List<string>> GetPermissionsForRoleAsync(Guid? roleId)
    {
        var permissionList = await _dbcontext.Role_Permission
            .IgnoreQueryFilters()
            .Where(rp => rp.RoleId == roleId)
            .Select(rp => rp.Permission.Name)
            .AsNoTracking().ToListAsync();
        return permissionList;
    }

    public async Task<PermissionListResponse> ListAsync(PermissionListRequest request)
    {
        string likeSearch = $"%{request.search ?? string.Empty}%";
        int pageNumber = request.PageNumber < 1 ? 1 : request.PageNumber;
        int pageSize = request.PageSize < 1 ? 10 : request.PageSize;

        var query = from d in _dbcontext.Permission
                    where d.IsActive &&
                          (EF.Functions.Like(d.Name, likeSearch) ||
                           EF.Functions.Like(d.Description, likeSearch))
                    orderby d.Name
                    select new PermissionResponseModel
                    {
                        Id = d.Id,
                        Name = d.Name,
                        Description = d.Description,
                        IsActive = d.IsActive,
                    };

        var totalRecords = await query.CountAsync();
        var items = await query
            .AsNoTracking()
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return new PermissionListResponse()
        {
            Collection = items,
            TotalRecords = totalRecords
        };
    }
}
