using AutoMapper;
using Empo.EmployeeService.Application.Leaves.LeaveType;
using Empo.EmployeeService.Application.Models;
using Empo.EmployeeService.Infrastructure.Data.Entities.Leave;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.LeaveRepository;

public class LeaveTypeRepository : ILeaveTypeService
{
    private readonly DbSet<LeaveTypeEntity> _dbSet;
    protected EmployeeContext _dbContext { get; }
    private IMapper _mapper { get; }

    public LeaveTypeRepository(EmployeeContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _dbSet = dbContext.Set<LeaveTypeEntity>();
        _mapper = mapper;
    }
    public async Task<LeaveTypeDto> AddAsync(CreateLeaveTypeRequest request)
    {
        var leaveTypeEntity = _mapper.Map<LeaveTypeEntity>(request);
        await _dbSet.AddAsync(leaveTypeEntity);
        await _dbContext.SaveChangesAsync();
        return new LeaveTypeDto { Id = leaveTypeEntity.Id };
    }

    public async Task<LeaveTypeRequestModel> GetAsyncById(Guid leaveTypeId)
    {
        var entity = _dbSet.AsNoTracking().Where(e => e.Id == leaveTypeId).FirstOrDefault();
        var leaveType = _mapper.Map<LeaveTypeRequestModel>(entity);
        return leaveType;
    }

    public async Task<GetLeaveTypeListResponse> ListAsync(GetLeaveTypeListRequest request)
    {
        string likeSearch = $"%{request.search}%";

        var query = (from d in _dbContext.LeaveType
                     where (
                     EF.Functions.Like(d.Name, likeSearch)
                     )
                     select new LeaveTypeRequestModel
                     {
                         Id = d.Id,
                         Name = d.Name,
                         DefaultDaysPerYear = d.DefaultDaysPerYear,
                         IsPaid = d.IsPaid,
                         IsActive = d.IsActive,
                     }).AsNoTracking().ToListAsync();

        var list = new GetLeaveTypeListResponse()
        {
            Collection = query.Result,
            TotalRecords = query.Result.Count()
        };
        return list;
    }

    public async Task<LeaveTypeDto> UpdateAsync(LeaveTypeRequestModel request)
    {
        var entity = await _dbContext.LeaveType.FirstOrDefaultAsync(e => e.Id == request.Id);
        _mapper.Map(request, entity!);
        await _dbContext.SaveChangesAsync();
        return new LeaveTypeDto { Id = entity!.Id };
    }

    public async Task<bool> IsLeaveTypeExistAsync(Guid id)
    {
        return await _dbContext.LeaveType.AnyAsync(e => e.Id == id);
    }

    public async Task<List<LeaveTypeRequestModel>> GetActiveAsync()
    {
        return await _dbContext.LeaveType
            .AsNoTracking()
            .Where(d => d.IsActive)
            .OrderBy(d => d.Name)
            .Select(d => new LeaveTypeRequestModel
            {
                Id = d.Id,
                Name = d.Name,
                DefaultDaysPerYear = d.DefaultDaysPerYear,
                IsPaid = d.IsPaid,
                IsActive = d.IsActive
            })
            .ToListAsync();
    }

    public async Task<LeaveTypeDto> UpdateStatusAsync(Guid id, bool isActive)
    {
        var entity = await _dbContext.LeaveType.FirstOrDefaultAsync(e => e.Id == id);
        entity!.IsActive = isActive;
        await _dbContext.SaveChangesAsync();
        return new LeaveTypeDto { Id = entity.Id };
    }
}
