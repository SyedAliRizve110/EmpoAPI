using Empo.EmployeeService.Application.AuthService.Intrfaces;
using Empo.EmployeeService.Infrastructure.Data.Entities.User;
using Microsoft.EntityFrameworkCore;

namespace Empo.EmployeeService.Infrastructure.Data.Repositories.AuthRepository;

public class PasswordResetOtpRepository : IPasswordResetOtpService
{
    private readonly EmployeeContext _dbContext;

    public PasswordResetOtpRepository(EmployeeContext dbContext)
    {
        _dbContext = dbContext;
    }

    public async Task SaveOtpAsync(Guid userId, string email, string otpHash, DateTime expiresAt)
    {
        var activeOtps = await _dbContext.PasswordResetOtp
            .Where(o => o.UserId == userId && !o.IsUsed)
            .ToListAsync();

        foreach (var old in activeOtps)
        {
            old.IsUsed = true;
        }

        await _dbContext.PasswordResetOtp.AddAsync(new PasswordResetOtpEntity
        {
            UserId = userId,
            Email = email,
            OtpHash = otpHash,
            ExpiresAt = expiresAt,
            AttemptCount = 0,
            IsUsed = false
        });

        await _dbContext.SaveChangesAsync();
    }

    public async Task<PasswordResetOtpModel?> GetLatestActiveByEmailAsync(string email)
    {
        return await _dbContext.PasswordResetOtp
            .AsNoTracking()
            .Where(o => o.Email.ToLower() == email.ToLower() && !o.IsUsed)
            .OrderByDescending(o => o.DateCreated)
            .Select(o => new PasswordResetOtpModel(
                o.Id,
                o.UserId,
                o.OtpHash,
                o.ExpiresAt,
                o.AttemptCount,
                o.IsUsed))
            .FirstOrDefaultAsync();
    }

    public async Task IncrementAttemptAsync(Guid otpId, int maxAttempts)
    {
        var otp = await _dbContext.PasswordResetOtp.FirstOrDefaultAsync(o => o.Id == otpId);
        if (otp == null)
            return;

        otp.AttemptCount += 1;
        if (otp.AttemptCount >= maxAttempts)
            otp.IsUsed = true;

        await _dbContext.SaveChangesAsync();
    }

    public async Task MarkAsUsedAsync(Guid otpId)
    {
        var otp = await _dbContext.PasswordResetOtp.FirstOrDefaultAsync(o => o.Id == otpId);
        if (otp == null)
            return;

        otp.IsUsed = true;
        await _dbContext.SaveChangesAsync();
    }
}
