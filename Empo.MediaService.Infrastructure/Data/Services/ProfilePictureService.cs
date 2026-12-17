using Empo.BuildingBlocks.Infrastructure.Configuration.ExceptionModel;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Infrastructure.Data.Services;
using Empo.MediaService.Application.ProfilePicture;
using Empo.MediaService.Application.ProfilePicture.Upload;
using Empo.MediaService.Infrastructure.Data.Entities.ProfilePicture;
using Microsoft.EntityFrameworkCore;

namespace Empo.MediaService.Infrastructure.Data.Services;

public class ProfilePictureService : IProfilePictureService
{
    private readonly MediaContext _dbContext;
    private readonly IFileStorageService _storage;
    private readonly IUserContextService _userContext;
    private const string ProfileContainer = "profile-pictures";
    private const long MaxFileSizeBytes = 2 * 1024 * 1024;

    private static readonly string[] AllowedTypes =
    {
        "image/jpeg", "image/png", "image/webp"
    };

    public ProfilePictureService(MediaContext dbContext, IFileStorageService storage, IUserContextService userContext)
    {
        _dbContext = dbContext;
        _storage = storage;
        _userContext = userContext;
    }

    public async Task<ProfilePictureResponse> UploadAsync(Guid employeeId, UploadProfilePictureRequest request, Guid userId)
    {
        if (employeeId == Guid.Empty)
            throw new BadRequestException("EmployeeId is required.");
        if (request.File is null || request.File.Length == 0)
            throw new BadRequestException("A file is required.");
        if (request.File.Length > MaxFileSizeBytes)
            throw new BadRequestException("File exceeds the 2 MB limit.");
        if (!AllowedTypes.Contains(request.File.ContentType, StringComparer.OrdinalIgnoreCase))
            throw new BadRequestException($"File type '{request.File.ContentType}' is not allowed for profile pictures.");

        var existingPictures = await _dbContext.ProfilePicture
            .Where(p => p.EmployeeId == employeeId)
            .ToListAsync();

        await using var stream = request.File.OpenReadStream();
        var tenantPrefix = _userContext.GetTenantId()?.ToString("N") ?? "default";
        var stored = await _storage.SaveAsync(stream, request.File.FileName, request.File.ContentType, $"{tenantPrefix}/{ProfileContainer}");

        if (existingPictures.Count > 0)
        {
            foreach (var old in existingPictures)
            {
                if (!string.IsNullOrWhiteSpace(old.StorageKey))
                {
                    try { await _storage.DeleteAsync(old.StorageKey); } catch { /* best-effort cleanup */ }
                }
            }
            _dbContext.ProfilePicture.RemoveRange(existingPictures);
        }

        var profile = new ProfilePictureEntity
        {
            EmployeeId = employeeId,
            UserId = userId,
            StorageKey = stored.StorageKey,
            Url = stored.PublicUrl,
            FileSizeBytes = stored.SizeInBytes,
        };

        _dbContext.ProfilePicture.Add(profile);
        await _dbContext.SaveChangesAsync();

        return new ProfilePictureResponse
        {
            Id = profile.Id,
            EmployeeId = profile.EmployeeId,
            UserId = profile.UserId,
            Url = profile.Url,
            FileSizeBytes = profile.FileSizeBytes,
        };
    }

    public async Task<ProfilePictureResponse?> GetByEmployeeIdAsync(Guid employeeId)
    {
        return await _dbContext.ProfilePicture
            .AsNoTracking()
            .Where(p => p.EmployeeId == employeeId)
            .OrderByDescending(p => p.DateCreated)
            .Select(p => new ProfilePictureResponse
            {
                Id = p.Id,
                EmployeeId = p.EmployeeId,
                UserId = p.UserId,
                Url = p.Url,
                FileSizeBytes = p.FileSizeBytes,
            })
            .FirstOrDefaultAsync();
    }

    public async Task<bool> DeleteAsync(Guid employeeId)
    {
        var existingPictures = await _dbContext.ProfilePicture
            .Where(p => p.EmployeeId == employeeId)
            .ToListAsync();

        if (existingPictures.Count == 0)
            return false;

        foreach (var old in existingPictures)
        {
            if (!string.IsNullOrWhiteSpace(old.StorageKey))
            {
                try { await _storage.DeleteAsync(old.StorageKey); } catch { /* best-effort cleanup */ }
            }
        }

        _dbContext.ProfilePicture.RemoveRange(existingPictures);
        await _dbContext.SaveChangesAsync();
        return true;
    }
}
