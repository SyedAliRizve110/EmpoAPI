using CloudinaryDotNet;
using Empo.BuildingBlocks.Infrastructure.Configuration.UserConfiguration;
using Empo.EmployeeService.Infrastructure.Data.Services;
using Empo.MediaService.Application.EmployeeDocument;
using Empo.MediaService.Application.Media;
using Empo.MediaService.Application.ProfilePicture;
using Empo.MediaService.Infrastructure.Data.Services;

namespace Empo.MediaService.Api
{
    public static class DependencyInjection
    {
    public static IServiceCollection AddInfrastructureServices(
        this IServiceCollection services,
        IConfiguration configuration
        ) => services.AddMediaModule(configuration);

    public static IServiceCollection AddMediaModule(
        this IServiceCollection services,
        IConfiguration configuration
        )
        {
            //services
            services.AddScoped<IUserContextService, UserContextService>();
            services.AddHttpClient<IFileStorageService, CloudinaryFileStorageService>();
            services.AddHttpClient<IEmployeeDirectoryClient, EmployeeDirectoryClient>();
            services.AddScoped<IMediaService, Infrastructure.Data.Services.MediaService>();
            services.AddSingleton(sp =>
            {
                var config = configuration.GetSection("Cloudinary");
                var account = new Account(
                    config["CloudName"],
                    config["ApiKey"],
                    config["ApiSecret"]
                );
                var cloudinary = new Cloudinary(account);
                cloudinary.Api.Secure = true; // Enforce HTTPS
                return cloudinary;
            });

            //repo
            services.AddScoped<IEmployeeDocumentService, DocumentService>();
            services.AddScoped<IProfilePictureService, ProfilePictureService>();
            return services;
        }
    }
}
