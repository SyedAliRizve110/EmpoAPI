using Empo.ApiGateway.Services;
using Empo.BuildingBlocks.Infrastructure.Configuration.Auth;
using Empo.EmloyeeService.Api;
using Empo.EmployeeService.Application.Notification.Models;
using Empo.EmployeeService.Infrastructure;
using Empo.EmployeeService.Infrastructure.Data.Mappers;
using Empo.MediaService.Api;
using Empo.MediaService.Application.Media;
using Empo.MediaService.Infrastructure;
using Empo.MediaService.Infrastructure.Data.Mappers;
using Microsoft.AspNetCore.Mvc.ApplicationParts;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddHttpContextAccessor();
builder.Services.AddMemoryCache();

var employeeApiAssembly = typeof(Empo.EmloyeeService.Api.Startup).Assembly;
var mediaApiAssembly = typeof(Empo.MediaService.Api.Startup).Assembly;

builder.Services.AddControllers()
    .ConfigureApplicationPartManager(apm =>
    {
        if (!apm.ApplicationParts.Any(p => p.Name == employeeApiAssembly.GetName().Name))
            apm.ApplicationParts.Add(new AssemblyPart(employeeApiAssembly));
        if (!apm.ApplicationParts.Any(p => p.Name == mediaApiAssembly.GetName().Name))
            apm.ApplicationParts.Add(new AssemblyPart(mediaApiAssembly));
    });

builder.Services.AddMediatR(cfg =>
{
    cfg.RegisterServicesFromAssembly(typeof(Empo.EmployeeService.Application.AssemblyReference).Assembly);
    cfg.RegisterServicesFromAssembly(typeof(Empo.MediaService.Application.AssemblyReference).Assembly);
    cfg.RegisterServicesFromAssembly(employeeApiAssembly);
    cfg.RegisterServicesFromAssembly(mediaApiAssembly);
});

builder.Services.AddAutoMapper(
    _ => { },
    typeof(EmployeeMapper).Assembly,
    typeof(MediaMapper).Assembly
);

builder.Services.Configure<NotificationOptions>(
    builder.Configuration.GetSection(NotificationOptions.SectionName));

// Shared JWT validation & permission policy provider (from BuildingBlocks)
builder.Services.AddSharedJwtAuth(builder.Configuration);

// Dual Neon / PostgreSQL DbContexts (keep separate DBs or fallback to DefaultConnection)
var employeeConn = builder.Configuration.GetConnectionString("EmployeeConnection")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");
var mediaConn = builder.Configuration.GetConnectionString("MediaConnection")
    ?? builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<EmployeeContext>(options =>
{
    options.UseNpgsql(employeeConn, sql =>
        sql.MigrationsAssembly(typeof(EmployeeContext).Assembly.GetName().Name));
});

builder.Services.AddDbContext<MediaContext>(options =>
{
    options.UseNpgsql(mediaConn, sql =>
        sql.MigrationsAssembly(typeof(MediaContext).Assembly.GetName().Name));
});

// Register both microservice modules & swap HTTP directory client for fast in-process lookup
builder.Services.AddEmployeeModule(builder.Configuration);
builder.Services.AddMediaModule(builder.Configuration);
builder.Services.Replace(ServiceDescriptor.Scoped<IEmployeeDirectoryClient, InProcessEmployeeDirectoryClient>());

// CORS (supports Cors:AllowedOrigins array or comma-separated Cors:AllowedOrigins string)
var corsOriginsConfig = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? builder.Configuration["Cors:AllowedOrigins"]?
        .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
    ?? Array.Empty<string>();

var allowedOrigins = corsOriginsConfig.Length > 0
    ? corsOriginsConfig
    : new[] { "http://localhost:5173", "http://localhost:4200" };

builder.Services.AddCors(options =>
{
    options.AddPolicy("GatewayCors", policy =>
    {
        policy.WithOrigins(allowedOrigins)
              .AllowAnyHeader()
              .AllowAnyMethod()
              .AllowCredentials();
    });
});

// Swagger with separate dropdowns per microservice
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("employee", new OpenApiInfo { Title = "Empo Employee Service API", Version = "v1" });
    options.SwaggerDoc("media", new OpenApiInfo { Title = "Empo Media Service API", Version = "v1" });

    options.DocInclusionPredicate((docName, apiDesc) =>
    {
        var assemblyName = (apiDesc.ActionDescriptor as ControllerActionDescriptor)
            ?.ControllerTypeInfo.Assembly.GetName().Name ?? string.Empty;

        return docName == "media"
            ? assemblyName.Contains("MediaService", StringComparison.OrdinalIgnoreCase)
            : !assemblyName.Contains("MediaService", StringComparison.OrdinalIgnoreCase);
    });

    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "Bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Enter your token like this: Bearer {your token}"
    });

    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

app.UseMiddleware<Empo.EmloyeeService.Api.GlobalExceptionMiddleware>();

if (builder.Configuration.GetValue<bool?>("Database:MigrateOnStartup") ?? true)
{
    Empo.EmloyeeService.Api.ServiceExtensions.InitializeDataBase(app);
    Empo.MediaService.Api.ServiceExtensions.InitializeDataBase(app);
}

var swaggerEnabled = app.Environment.IsDevelopment()
    || builder.Configuration.GetValue<bool>("Swagger:Enabled");

if (swaggerEnabled)
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/employee/swagger.json", "Empo Employee Service API");
        c.SwaggerEndpoint("/swagger/media/swagger.json", "Empo Media Service API");
    });
}

if (app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseRouting();
app.UseCors("GatewayCors");
app.UseAuthentication();
app.UseAuthorization();

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "Empo.ApiGateway" }))
   .AllowAnonymous();

app.MapControllers();

app.Run();
