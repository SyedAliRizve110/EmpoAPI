using AutoMapper;
using Empo.EmployeeService.Application.Leaves.Holiday;
using Empo.EmployeeService.Application.Leaves.Holiday.CreateHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.InitializeHolidays;
using Empo.EmployeeService.Application.Leaves.Holiday.ListHoliday;
using Empo.EmployeeService.Application.Leaves.Holiday.UpdateHoliday;
using Empo.EmployeeService.Application.Models;
using Empo.EmployeeService.Infrastructure.Data.Entities.Leave;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.LeaveRepository;

public class HolidayRepository : IHolidayService
{
    private readonly EmployeeContext _dbContext;
    private readonly IMapper _mapper;

    public HolidayRepository(EmployeeContext dbContext, IMapper mapper)
    {
        _dbContext = dbContext;
        _mapper = mapper;
    }

    public async Task<bool> IsHolidayExistAsync(Guid id)
    {
        return await _dbContext.Holiday.AnyAsync(h => h.Id == id);
    }

    public async Task<bool> IsHolidayDuplicateAsync(string name, DateOnly date, Guid? excludeId = null)
    {
        var normalizedName = name.Trim().ToLower();
        return await _dbContext.Holiday.AnyAsync(h =>
            h.Date == date &&
            h.Name.ToLower() == normalizedName &&
            (!excludeId.HasValue || h.Id != excludeId.Value));
    }

    public async Task<bool> IsAnyHolidayDuplicateAsync(List<CreateHolidayItemRequest> holidays)
    {
        var dates = holidays.Select(h => h.Date).Distinct().ToList();
        var existingOnDates = await _dbContext.Holiday
            .Where(h => dates.Contains(h.Date))
            .Select(h => new { Name = h.Name.ToLower(), h.Date })
            .AsNoTracking()
            .ToListAsync();

        var existingSet = existingOnDates
            .Select(e => (e.Name, e.Date))
            .ToHashSet();

        return holidays.Any(h => existingSet.Contains((h.Name.Trim().ToLowerInvariant(), h.Date)));
    }

    public async Task<HolidayModel?> GetByIdAsync(Guid id)
    {
        var entity = await _dbContext.Holiday
            .AsNoTracking()
            .FirstOrDefaultAsync(h => h.Id == id);

        return entity == null ? null : _mapper.Map<HolidayModel>(entity);
    }

    public async Task<List<HolidayDto>> AddRangeAsync(CreateHolidayRequest request)
    {
        var entities = request.Holidays.Select(item => new HolidayEntity
        {
            Name = item.Name.Trim(),
            Date = item.Date,
            Description = item.Description,
            Type = item.Type,
            IsRecurring = item.IsRecurring
        }).ToList();

        await _dbContext.Holiday.AddRangeAsync(entities);
        await _dbContext.SaveChangesAsync();

        return entities.Select(e => new HolidayDto { Id = e.Id }).ToList();
    }

    public async Task<HolidayDto> UpdateAsync(UpdateHolidayRequest request)
    {
        var entity = await _dbContext.Holiday.FirstOrDefaultAsync(h => h.Id == request.Id);
        entity!.Name = request.Name.Trim();
        entity.Date = request.Date;

        await _dbContext.SaveChangesAsync();
        return new HolidayDto { Id = entity.Id };
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var entity = await _dbContext.Holiday.FirstOrDefaultAsync(h => h.Id == id);
        _dbContext.Holiday.Remove(entity!);
        await _dbContext.SaveChangesAsync();
        return true;
    }

    public async Task<HolidayListResponse> ListAsync(HolidayListRequest request)
    {
        var query = _dbContext.Holiday.AsNoTracking().AsQueryable();

        if (request.Year.HasValue)
        {
            query = query.Where(h => h.Date.Year == request.Year.Value);
        }

        if (!string.IsNullOrWhiteSpace(request.Search))
        {
            var likeSearch = $"%{request.Search.Trim()}%";
            query = query.Where(h => EF.Functions.Like(h.Name, likeSearch));
        }

        var totalRecords = await query.CountAsync();

        var collection = await query
            .OrderBy(h => h.Date)
            .Skip((request.PageNumber - 1) * request.PageSize)
            .Take(request.PageSize)
            .Select(h => new HolidayModel
            {
                Id = h.Id,
                Name = h.Name,
                Date = h.Date,
                Description = h.Description,
                Type = h.Type,
                IsRecurring = h.IsRecurring
            })
            .ToListAsync();

        return new HolidayListResponse
        {
            Collection = collection,
            TotalRecords = totalRecords
        };
    }

    public async Task<bool> HasHolidaysForYearAsync(int year)
    {
        var start = new DateOnly(year, 1, 1);
        var end = new DateOnly(year, 12, 31);
        return await _dbContext.Holiday
            .AsNoTracking()
            .AnyAsync(h => h.Date >= start && h.Date <= end);
    }

    public async Task<InitializeHolidaysResponse> InitializeYearAsync(int targetYear)
    {
        var sourceYear = targetYear - 1;
        var prevStart = new DateOnly(sourceYear, 1, 1);
        var prevEnd = new DateOnly(sourceYear, 12, 31);

        var recurring = await _dbContext.Holiday
            .AsNoTracking()
            .Where(h => h.IsRecurring && h.Date >= prevStart && h.Date <= prevEnd)
            .OrderBy(h => h.Date)
            .ToListAsync();

        if (recurring.Count == 0)
        {
            return new InitializeHolidaysResponse
            {
                Year = targetYear,
                SourceYear = sourceYear,
                HolidaysCreated = 0,
                Message = $"No recurring holidays found in {sourceYear} to copy."
            };
        }

        var newHolidays = recurring.Select(h => new HolidayEntity
        {
            Name = h.Name,
            Description = h.Description,
            Type = h.Type,
            IsRecurring = true,
            Date = new DateOnly(
                targetYear,
                h.Date.Month,
                Math.Min(h.Date.Day, DateTime.DaysInMonth(targetYear, h.Date.Month)))
        }).ToList();

        await _dbContext.Holiday.AddRangeAsync(newHolidays);
        await _dbContext.SaveChangesAsync();

        return new InitializeHolidaysResponse
        {
            Year = targetYear,
            SourceYear = sourceYear,
            HolidaysCreated = newHolidays.Count,
            Message = $"Initialized {newHolidays.Count} recurring holidays from {sourceYear} into {targetYear}."
        };
    }
}
