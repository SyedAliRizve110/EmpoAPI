using System.Net;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Empo.EmployeeService.Infrastructure.Data.Services;

namespace Empo.MediaService.Infrastructure.Data.Services;

public class CloudinaryFileStorageService : IFileStorageService
{
    private readonly Cloudinary _cloudinary;
    private readonly HttpClient _httpClient;

    public CloudinaryFileStorageService(Cloudinary cloudinary, HttpClient httpClient)
    {
        _cloudinary = cloudinary;
        _httpClient = httpClient;
    }

    public async Task<StoredFile> SaveAsync(Stream fileStream, string fileName, string contentType, string container)
    {
        var resourceType = GetResourceType(contentType);
        var id = Guid.NewGuid().ToString("N");
        var publicId = resourceType == ResourceType.Raw
            ? $"{container}/{id}{Path.GetExtension(fileName)}"
            : $"{container}/{id}";

        var file = new FileDescription(fileName, fileStream);

        UploadResult result = resourceType switch
        {
            ResourceType.Image => await _cloudinary.UploadAsync(new ImageUploadParams { File = file, PublicId = publicId }),
            ResourceType.Video => await _cloudinary.UploadAsync(new VideoUploadParams { File = file, PublicId = publicId }),
            _ => await _cloudinary.UploadAsync(new RawUploadParams { File = file, PublicId = publicId })
        };

        if (result.Error is not null)
            throw new InvalidOperationException($"Cloudinary upload failed: {result.Error.Message}");

        var storageKey = $"{resourceType.ToString().ToLowerInvariant()}:{result.PublicId}";
        return new StoredFile(storageKey, result.SecureUrl.ToString(), result.Bytes, contentType);
    }

    public async Task DeleteAsync(string storageKey)
    {
        var (resourceType, publicId) = ParseStorageKey(storageKey);
        await _cloudinary.DestroyAsync(new DeletionParams(publicId) { ResourceType = resourceType });
    }

    public async Task<Stream> OpenReadAsync(string storageKey)
    {
        var (resourceType, publicId) = ParseStorageKey(storageKey);
        var url = _cloudinary.Api.UrlImgUp
            .Secure(true)
            .ResourceType(resourceType.ToString().ToLowerInvariant())
            .Signed(true)
            .BuildUrl(publicId);

        using var response = await _httpClient.GetAsync(url);
        if (response.StatusCode == HttpStatusCode.NotFound)
            return null!;

        response.EnsureSuccessStatusCode();
        var ms = new MemoryStream();
        await response.Content.CopyToAsync(ms);
        ms.Position = 0;
        return ms;
    }

    private static ResourceType GetResourceType(string contentType) =>
        contentType.StartsWith("image/", StringComparison.OrdinalIgnoreCase) ? ResourceType.Image :
        contentType.StartsWith("video/", StringComparison.OrdinalIgnoreCase) ? ResourceType.Video :
        ResourceType.Raw;

    private static (ResourceType ResourceType, string PublicId) ParseStorageKey(string storageKey)
    {
        var idx = storageKey.IndexOf(':');
        if (idx <= 0)
            return (ResourceType.Raw, storageKey);

        var prefix = storageKey[..idx];
        var publicId = storageKey[(idx + 1)..];
        var resourceType = prefix.ToLowerInvariant() switch
        {
            "image" => ResourceType.Image,
            "video" => ResourceType.Video,
            _ => ResourceType.Raw
        };

        return (resourceType, publicId);
    }
}
