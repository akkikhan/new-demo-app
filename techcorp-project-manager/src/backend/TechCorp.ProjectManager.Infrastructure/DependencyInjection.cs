using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Graph;
using Microsoft.Identity.Web;
using TechCorp.ProjectManager.Domain.Entities;
using TechCorp.ProjectManager.Domain.Interfaces;
using TechCorp.ProjectManager.Infrastructure.Authentication;
using TechCorp.ProjectManager.Infrastructure.Authorization;
using TechCorp.ProjectManager.Infrastructure.Data;
using TechCorp.ProjectManager.Infrastructure.Repositories;
using TechCorp.ProjectManager.Infrastructure.Services;

namespace TechCorp.ProjectManager.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services, 
        IConfiguration configuration)
    {
        // Add DbContext
        services.AddDbContext<ApplicationDbContext>(options =>
        {
            var connectionString = configuration.GetConnectionString("DefaultConnection");
            options.UseSqlite(connectionString, sqliteOptions =>
            {
                sqliteOptions.CommandTimeout(120);
            });

            // Enable sensitive data logging in development
            if (bool.TryParse(configuration["Logging:EnableSensitiveDataLogging"], out bool enableSensitive) && enableSensitive)
            {
                options.EnableSensitiveDataLogging();
            }

            // Enable detailed errors in development
            if (bool.TryParse(configuration["Logging:EnableDetailedErrors"], out bool enableDetailed) && enableDetailed)
            {
                options.EnableDetailedErrors();
            }
        });

        // Register repositories
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();
        services.AddScoped(typeof(IRepository<>), typeof(Repository<>));

        // Register Unit of Work
        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Register additional infrastructure services
        services.AddInfrastructureServices();

        return services;
    }

    private static IServiceCollection AddInfrastructureServices(this IServiceCollection services)
    {
        // Add auditing service
        services.AddScoped<IAuditService, AuditService>();

        // Add file storage service
        services.AddScoped<IFileStorageService, FileStorageService>();

        // Add email service
        services.AddScoped<IEmailService, EmailService>();

        // Add notification service
        services.AddScoped<INotificationService, NotificationService>();

        // Add Azure AD services (conditionally - only if Microsoft.Graph package is available)
        try
        {
            // These will be registered in the API project where the packages are available
            // services.AddScoped<IAzureAdService, AzureAdService>();
            // services.AddScoped<IClaimsTransformation, AzureAdClaimsTransformation>();
            // services.AddScoped<IAuthorizationHandler, PermissionAuthorizationHandler>();
            // services.AddScoped<IAuthorizationHandler, RoleOrPermissionAuthorizationHandler>();
        }
        catch
        {
            // Microsoft.Graph not available in Infrastructure project
        }

        return services;
    }
}

// Auditing service for tracking changes
public interface IAuditService
{
    Task LogAsync(string action, string entityType, Guid? entityId = null,
        string? details = null,
        Guid? userId = null,
        string? ipAddress = null, 
        string? userAgent = null,
        string severity = "Info",
        CancellationToken cancellationToken = default);
}

public class AuditService : IAuditService
{
    private readonly IUnitOfWork _unitOfWork;

    public AuditService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task LogAsync(string action, string entityType, Guid? entityId = null,
        string? details = null,
        Guid? userId = null,
        string? ipAddress = null, 
        string? userAgent = null,
        string severity = "Info",
        CancellationToken cancellationToken = default)
    {
        var auditLog = new Domain.Entities.AuditLog
        {
            Action = action,
            TableName = entityType ?? "Unknown",
            UserEmail = "system@techcorp.com",
            EntityType = entityType,
            EntityId = entityId?.ToString(),
            Details = details,
            UserId = userId ?? Guid.Empty,
            IpAddress = ipAddress ?? "Unknown",
            UserAgent = userAgent,
            Timestamp = DateTime.UtcNow,
            Severity = severity
        };

        await _unitOfWork.AuditLogs.AddAsync(auditLog);
    }
}

// File storage service interface
public interface IFileStorageService
{
    Task<string> SaveFileAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default);
    Task<Stream> GetFileAsync(string filePath, CancellationToken cancellationToken = default);
    Task<bool> DeleteFileAsync(string filePath, CancellationToken cancellationToken = default);
    Task<bool> FileExistsAsync(string filePath, CancellationToken cancellationToken = default);
    Task<long> GetFileSizeAsync(string filePath, CancellationToken cancellationToken = default);
    string GetFileUrl(string filePath);
}

public class FileStorageService : IFileStorageService
{
    private readonly string _basePath;
    private readonly string _baseUrl;

    public FileStorageService(IConfiguration configuration)
    {
        _basePath = configuration["FileStorage:BasePath"] ?? "uploads";
        _baseUrl = configuration["FileStorage:BaseUrl"] ?? "/files";
        
        // Ensure directory exists
        if (!Directory.Exists(_basePath))
        {
            Directory.CreateDirectory(_basePath);
        }
    }

    public async Task<string> SaveFileAsync(Stream fileStream, string fileName, string contentType, CancellationToken cancellationToken = default)
    {
        var fileExtension = Path.GetExtension(fileName);
        var uniqueFileName = $"{Guid.NewGuid()}{fileExtension}";
        var relativePath = Path.Combine("documents", DateTime.UtcNow.ToString("yyyy/MM/dd"), uniqueFileName);
        var fullPath = Path.Combine(_basePath, relativePath);
        
        // Ensure directory exists
        var directory = Path.GetDirectoryName(fullPath);
        if (!Directory.Exists(directory))
        {
            Directory.CreateDirectory(directory!);
        }

        await using var fileStreamWrite = new FileStream(fullPath, FileMode.Create);
        await fileStream.CopyToAsync(fileStreamWrite, cancellationToken);

        return relativePath.Replace('\\', '/');
    }

    public async Task<Stream> GetFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        return new FileStream(fullPath, FileMode.Open, FileAccess.Read);
    }

    public async Task<bool> DeleteFileAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        if (File.Exists(fullPath))
        {
            File.Delete(fullPath);
            return true;
        }
        return false;
    }

    public async Task<bool> FileExistsAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        return File.Exists(fullPath);
    }

    public async Task<long> GetFileSizeAsync(string filePath, CancellationToken cancellationToken = default)
    {
        var fullPath = Path.Combine(_basePath, filePath);
        if (!File.Exists(fullPath))
        {
            throw new FileNotFoundException($"File not found: {filePath}");
        }

        var fileInfo = new FileInfo(fullPath);
        return fileInfo.Length;
    }

    public string GetFileUrl(string filePath)
    {
        return $"{_baseUrl}/{filePath}";
    }
}

// Email service interface
public interface IEmailService
{
    Task SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
    Task SendEmailAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default);
}

public class EmailService : IEmailService
{
    public async Task SendEmailAsync(string to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        // Implementation would go here - could use SendGrid, AWS SES, etc.
        // For now, just log the email attempt
        Console.WriteLine($"Email would be sent to: {to}, Subject: {subject}");
        await Task.CompletedTask;
    }

    public async Task SendEmailAsync(IEnumerable<string> to, string subject, string body, bool isHtml = true, CancellationToken cancellationToken = default)
    {
        // Implementation would go here
        Console.WriteLine($"Email would be sent to: {string.Join(", ", to)}, Subject: {subject}");
        await Task.CompletedTask;
    }
}

// Notification service interface
public interface INotificationService
{
    Task SendNotificationAsync(Guid userId, string title, string message, string? actionUrl = null, CancellationToken cancellationToken = default);
    Task SendBroadcastNotificationAsync(string title, string message, string? actionUrl = null, CancellationToken cancellationToken = default);
}

public class NotificationService : INotificationService
{
    public async Task SendNotificationAsync(Guid userId, string title, string message, string? actionUrl = null, CancellationToken cancellationToken = default)
    {
        // Implementation would integrate with SignalR hub
        Console.WriteLine($"Notification for user {userId}: {title} - {message}");
        await Task.CompletedTask;
    }

    public async Task SendBroadcastNotificationAsync(string title, string message, string? actionUrl = null, CancellationToken cancellationToken = default)
    {
        // Implementation would integrate with SignalR hub
        Console.WriteLine($"Broadcast notification: {title} - {message}");
        await Task.CompletedTask;
    }
}
