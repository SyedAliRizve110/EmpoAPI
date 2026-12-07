using AutoMapper;
using Empo.EmployeeService.Application.EmployeeEducation;
using Empo.EmployeeService.Application.EmployeeEducation.CreateEmployeeEducation;
using Empo.EmployeeService.Infrastructure.Data.Entities.Education;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories;

public class EmployeeEducationRepository : IEmployeeEducationService
{
    private DbSet<EmployeeEducationEntity> _dbSet;
    protected EmployeeContext _dbContext { get; set; }
    private IMapper _mapper { get; }

    public EmployeeEducationRepository(EmployeeContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<EmployeeEducationEntity>();
        _mapper = mapper;
    }

    public async Task<Guid> AddEmployeeEducation(CreateEducationRequestModel model)
    {
        foreach (var education in model.Education)
        {
            var entity = _mapper.Map<EmployeeEducationEntity>(education);
            await _dbSet.AddAsync(entity);
        }
        await _dbContext.SaveChangesAsync();
        return model.Education.First().EmployeeId;
    }

    public async Task<Guid> UpdateEmployeeEducation(EmployeeEducationModel request)
    {
        var _request = _mapper.Map<EmployeeEducationEntity>(request);
        _dbSet.Update(_request);
        await _dbContext.SaveChangesAsync();
        return _request.Id;
    }

    public async Task<EmployeeEducationModel> GetEmployeeEducationById(Guid id)
    {
        var entity = await _dbSet.AsNoTracking().FirstOrDefaultAsync(e => e.Id == id);
        return entity == null ? null : _mapper.Map<EmployeeEducationModel>(entity);
    }

    public async Task<List<EmployeeEducationModel>> GetEmployeeEducationList(Guid employeeId)
    {
        var list = await _dbSet.AsNoTracking()
            .Where(e => e.EmployeeId == employeeId)
            .OrderBy(e => e.StartYear)
            .ToListAsync();
        return _mapper.Map<List<EmployeeEducationModel>>(list);
    }
}
