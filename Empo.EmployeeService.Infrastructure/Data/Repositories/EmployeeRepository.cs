using AutoMapper;
using Empo.EmployeeService.Application.CommonRequestModel;
using Empo.EmployeeService.Application.Employees.Celebrations;
using Empo.EmployeeService.Application.Employees.CreateEmployee;
using Empo.EmployeeService.Application.Employees.EmployeesModel;
using Empo.EmployeeService.Application.Employees.GetEmployeeList;
using Empo.EmployeeService.Application.Employees.ServiceInterface;
using Empo.EmployeeService.Application.Employees.UserSummaries;
using Empo.EmployeeService.Infrastructure.Data.Entities.CommonEntity;
using Empo.EmployeeService.Infrastructure.Data.Entities.Employee;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories;

public class EmployeeRepository : IEmployeeService
{
    private DbSet<EmployeeEntity> _dbSet;
    protected EmployeeContext _dbContext { get; set; }
    private IMapper _mapper { get; }

    public EmployeeRepository(EmployeeContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _dbSet = _dbContext.Set<EmployeeEntity>();
        _mapper = mapper;
    }

    public async Task<bool> IsEmployeeExist(Guid employeeId)
    {
        var employeeExists = await _dbContext.Employee.AnyAsync(e => e.Id == employeeId);
        return employeeExists;
    }
    public async Task<Guid> AddEmployee(CreateEmployeeRequestModel request)
    {
        var employeeEntity = _mapper.Map<EmployeeEntity>(request);
        employeeEntity.IsActive = true;
        employeeEntity.DateOfJoining ??= DateOnly.FromDateTime(DateTime.UtcNow);
        await _dbSet.AddAsync(employeeEntity);
        await _dbContext.SaveChangesAsync();
        return employeeEntity.Id;
    }

    public async Task<Guid> UpdateEmployee(EmployeeModel request)
    {
        var employeeEntity = await _dbContext.Employee
            .Include(e => e.Address)
            .Include(e => e.Phone)
            .FirstOrDefaultAsync(e => e.Id == request.Id);

        if (employeeEntity == null)
            return Guid.Empty;

        employeeEntity.FirstName = request.FirstName;
        employeeEntity.LastName = request.LastName;
        employeeEntity.Email = request.Email;
        employeeEntity.DateOfBirth = request.DateOfBirth;

        await UpsertAddressAsync(employeeEntity, request.Address);
        await UpsertPhoneAsync(employeeEntity, request.Phone);

        await _dbContext.SaveChangesAsync();
        return employeeEntity.Id;
    }

    private async Task UpsertAddressAsync(EmployeeEntity employeeEntity, AddressModel? address)
    {
        if (address == null)
            return;

        if (employeeEntity.Address == null)
        {
            var newAddress = new AddressEntity { Id = Guid.NewGuid() };
            await _dbContext.Address.AddAsync(newAddress);
            employeeEntity.Address = newAddress;
            employeeEntity.AddressId = newAddress.Id;
        }

        employeeEntity.Address.Address1 = address.Address1 ?? string.Empty;
        employeeEntity.Address.Address2 = address.Address2 ?? string.Empty;
        employeeEntity.Address.City = address.City ?? string.Empty;
        employeeEntity.Address.State = address.State ?? string.Empty;
        employeeEntity.Address.ZipCode = address.ZipCode ?? string.Empty;
        employeeEntity.Address.Country = address.Country ?? string.Empty;
    }

    private async Task UpsertPhoneAsync(EmployeeEntity employeeEntity, EmployeePhoneModel? phone)
    {
        if (phone == null)
            return;

        if (employeeEntity.Phone == null)
        {
            var newPhone = new EmployeePhoneEntity
            {
                Id = Guid.NewGuid(),
                EmployeeId = employeeEntity.Id
            };
            await _dbContext.Phone.AddAsync(newPhone);
            employeeEntity.Phone = newPhone;
        }

        employeeEntity.Phone.CountryCode = phone.CountryCode ?? string.Empty;
        employeeEntity.Phone.Number = phone.Number ?? string.Empty;
    }

    public async Task<bool> IsEmployeeEmailExistsAsync(string email)
    {
        var normalizedEmail = (email ?? string.Empty).Trim().ToLower();
        return await _dbSet.AnyAsync(e => e.Email.ToLower() == normalizedEmail);
    }

    public async Task<EmployeeListModel> GetEmployeeDetails(Guid employeeId)
    {
        return (await _dbSet
            .AsNoTracking()
            .Where(e => e.Id == employeeId)
            .Select(v => new EmployeeListModel
            {
                Id = v.Id,
                FirstName = v.FirstName,
                LastName = v.LastName,
                Email = v.Email,
                DateOfBirth = v.DateOfBirth,
                DateOfJoining = v.DateOfJoining,
                DateCreated = v.DateCreated,
                IsActive = v.IsActive,
                AddressId = v.AddressId,
                DepartmentId = v.DepartmentId,
                DepartmentName = v.Department != null ? v.Department.Name : null,
                BranchId = v.BranchId,
                BranchName = v.Branch != null ? v.Branch.Name : null,
                DesignationId = v.DesignationId,
                DesignationName = v.Designation != null ? v.Designation.Name : null,
                Address = v.Address != null ? new AddressModel
                {
                    Id = v.Address.Id,
                    Address1 = v.Address.Address1,
                    Address2 = v.Address.Address2,
                    City = v.Address.City,
                    State = v.Address.State,
                    ZipCode = v.Address.ZipCode,
                    Country = v.Address.Country
                } : null!,
                Phone = v.Phone != null ? new EmployeePhoneModel
                {
                    Id = v.Phone.Id,
                    CountryCode = v.Phone.CountryCode,
                    Number = v.Phone.Number
                } : null!
            })
            .FirstOrDefaultAsync())!;
    }

    public async Task<EmployeeEntity> ActivateEmployee(EmployeeEntity entity)
    {
        entity.IsActive = true;
        return entity;
    }

    public async Task<GetEmployeeListResponse> EmployeeListAsync(GetEmployeeListRequest request)
    {
        var query = _dbContext.Employee
            .AsNoTracking()
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.search))
        {
            string likeSearch = $"%{request.search.Trim()}%";
            query = query.Where(v =>
                EF.Functions.Like(v.FirstName, likeSearch) ||
                EF.Functions.Like(v.LastName, likeSearch) ||
                EF.Functions.Like(v.Email, likeSearch) ||
                (v.Phone != null && EF.Functions.Like(v.Phone.Number, likeSearch)));
        }

        if (request.DepartmentId.HasValue && request.DepartmentId.Value != Guid.Empty)
            query = query.Where(v => v.DepartmentId == request.DepartmentId.Value);

        if (request.BranchId.HasValue && request.BranchId.Value != Guid.Empty)
            query = query.Where(v => v.BranchId == request.BranchId.Value);

        if (request.DesignationId.HasValue && request.DesignationId.Value != Guid.Empty)
            query = query.Where(v => v.DesignationId == request.DesignationId.Value);

        if (request.IsActive.HasValue)
            query = query.Where(v => v.IsActive == request.IsActive.Value);

        var totalRecords = await query.CountAsync();
        var collection = await query
            .OrderBy(v => v.FirstName)
            .ThenBy(v => v.LastName)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(v => new EmployeeListModel
            {
                Id = v.Id,
                FirstName = v.FirstName,
                LastName = v.LastName,
                Email = v.Email,
                DateOfBirth = v.DateOfBirth,
                DateOfJoining = v.DateOfJoining,
                DateCreated = v.DateCreated,
                IsActive = v.IsActive,
                AddressId = v.AddressId,
                DepartmentId = v.DepartmentId,
                DepartmentName = v.Department != null ? v.Department.Name : null,
                BranchId = v.BranchId,
                BranchName = v.Branch != null ? v.Branch.Name : null,
                DesignationId = v.DesignationId,
                DesignationName = v.Designation != null ? v.Designation.Name : null,
                Address = v.Address != null ? new AddressModel
                {
                    Id = v.Address.Id,
                    Address1 = v.Address.Address1,
                    Address2 = v.Address.Address2,
                    City = v.Address.City,
                    State = v.Address.State,
                    ZipCode = v.Address.ZipCode,
                    Country = v.Address.Country
                } : null!,
                Phone = v.Phone != null ? new EmployeePhoneModel
                {
                    Id = v.Phone.Id,
                    CountryCode = v.Phone.CountryCode,
                    Number = v.Phone.Number
                } : null!
            })
            .ToListAsync();

        return new GetEmployeeListResponse
        {
            Collection = collection,
            TotalRecords = totalRecords
        };
    }

    public async Task<List<UserSummaryModel>> GetUserSummariesAsync(List<Guid> userIds)
    {
        var distinctIds = userIds?
            .Where(id => id != Guid.Empty)
            .Distinct()
            .ToList() ?? new List<Guid>();

        if (distinctIds.Count == 0)
            return new List<UserSummaryModel>();

        return await _dbContext.User
            .AsNoTracking()
            .Include(u => u.Employee)
            .Where(u => distinctIds.Contains(u.Id))
            .Select(u => new UserSummaryModel
            {
                UserId = u.Id,
                EmployeeId = u.EmployeeId,
                FullName = u.Employee != null
                    ? (u.Employee.FirstName + " " + u.Employee.LastName).Trim()
                    : u.UserName,
                Email = u.Employee != null ? u.Employee.Email : u.Email
            })
            .ToListAsync();
    }

    public async Task UpdateStatusAsync(Guid employeeId, bool isActive)
    {
        var employee = await _dbContext.Employee.FirstOrDefaultAsync(e => e.Id == employeeId);
        if (employee == null)
            return;

        employee.IsActive = isActive;

        if (!isActive)
        {
            var linkedUsers = await _dbContext.User
                .Where(u => u.EmployeeId == employeeId)
                .ToListAsync();

            var userIds = linkedUsers.Select(u => u.Id).ToList();
            foreach (var user in linkedUsers)
            {
                user.IsActive = false;
            }

            if (userIds.Count > 0)
            {
                var tokens = await _dbContext.RefreshToken
                    .Where(t => userIds.Contains(t.UserId))
                    .ToListAsync();
                if (tokens.Count > 0)
                    _dbContext.RefreshToken.RemoveRange(tokens);
            }
        }

        await _dbContext.SaveChangesAsync();
    }

    public async Task<List<EmployeeListModel>> GetByManagerIdAsync(Guid managerId)
    {
        return await _dbContext.Employee
            .AsNoTracking()
            .Where(v => v.Id != managerId &&
                ((v.Department != null && v.Department.ManagerId == managerId) ||
                 (v.Branch != null && v.Branch.ManagerId == managerId)))
            .OrderBy(v => v.FirstName)
            .ThenBy(v => v.LastName)
            .Select(v => new EmployeeListModel
            {
                Id = v.Id,
                FirstName = v.FirstName,
                LastName = v.LastName,
                Email = v.Email,
                DateOfBirth = v.DateOfBirth,
                DateOfJoining = v.DateOfJoining,
                DateCreated = v.DateCreated,
                IsActive = v.IsActive,
                AddressId = v.AddressId,
                DepartmentId = v.DepartmentId,
                DepartmentName = v.Department != null ? v.Department.Name : null,
                BranchId = v.BranchId,
                BranchName = v.Branch != null ? v.Branch.Name : null,
                DesignationId = v.DesignationId,
                DesignationName = v.Designation != null ? v.Designation.Name : null,
                Address = v.Address != null ? new AddressModel
                {
                    Id = v.Address.Id,
                    Address1 = v.Address.Address1,
                    Address2 = v.Address.Address2,
                    City = v.Address.City,
                    State = v.Address.State,
                    ZipCode = v.Address.ZipCode,
                    Country = v.Address.Country
                } : null!,
                Phone = v.Phone != null ? new EmployeePhoneModel
                {
                    Id = v.Phone.Id,
                    CountryCode = v.Phone.CountryCode,
                    Number = v.Phone.Number
                } : null!
            })
            .ToListAsync();
    }

    public async Task<List<CelebrationModel>> GetCelebrationsAsync(int days)
    {
        var today = DateOnly.FromDateTime(DateTime.Today);
        var windowEnd = today.AddDays(days);

        var employees = await _dbContext.Employee
            .AsNoTracking()
            .Where(e => e.IsActive)
            .Select(e => new
            {
                e.Id,
                FullName = (e.FirstName + " " + e.LastName).Trim(),
                DepartmentName = e.Department != null ? e.Department.Name : null,
                e.DateOfBirth,
                e.DateCreated,
                EarliestWorkStart = e.WorkHistory != null && e.WorkHistory.Any()
                    ? e.WorkHistory.Min(w => (DateOnly?)w.StartDate)
                    : null
            })
            .ToListAsync();

        var results = new List<CelebrationModel>();

        foreach (var emp in employees)
        {
            if (emp.DateOfBirth != default)
            {
                var nextBday = GetNextOccurrence(emp.DateOfBirth, today);
                if (nextBday >= today && nextBday <= windowEnd)
                {
                    results.Add(new CelebrationModel
                    {
                        EmployeeId = emp.Id,
                        FullName = emp.FullName,
                        DepartmentName = emp.DepartmentName,
                        EventType = "Birthday",
                        EventDate = nextBday,
                        YearsOfService = null
                    });
                }
            }

            var hireDate = emp.EarliestWorkStart ?? DateOnly.FromDateTime(emp.DateCreated);
            if (hireDate != default && hireDate < today)
            {
                var nextAnniv = GetNextOccurrence(hireDate, today);
                if (nextAnniv >= today && nextAnniv <= windowEnd)
                {
                    var years = nextAnniv.Year - hireDate.Year;
                    if (years >= 1)
                    {
                        results.Add(new CelebrationModel
                        {
                            EmployeeId = emp.Id,
                            FullName = emp.FullName,
                            DepartmentName = emp.DepartmentName,
                            EventType = "WorkAnniversary",
                            EventDate = nextAnniv,
                            YearsOfService = years
                        });
                    }
                }
            }
        }

        return results
            .OrderBy(c => c.EventDate)
            .ThenBy(c => c.FullName)
            .ToList();
    }

    private static DateOnly GetNextOccurrence(DateOnly sourceDate, DateOnly today)
    {
        var day = Math.Min(sourceDate.Day, DateTime.DaysInMonth(today.Year, sourceDate.Month));
        var candidate = new DateOnly(today.Year, sourceDate.Month, day);
        if (candidate < today)
        {
            var nextYear = today.Year + 1;
            var nextDay = Math.Min(sourceDate.Day, DateTime.DaysInMonth(nextYear, sourceDate.Month));
            candidate = new DateOnly(nextYear, sourceDate.Month, nextDay);
        }
        return candidate;
    }
}