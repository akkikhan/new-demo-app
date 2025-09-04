using ClaimDesk.API.Models;

namespace ClaimDesk.API.Services
{
    public interface IAuthService
    {
        Task<User?> GetUserByEmailAsync(string email);
        Task<User?> GetUserByAzureAdObjectIdAsync(string azureAdObjectId);
        Task<User> CreateUserAsync(User user);
        Task<User> UpdateUserAsync(User user);
        Task<bool> ValidateUserPermissionAsync(string userId, string permission);
        Task<List<string>> GetUserPermissionsAsync(string userId);
        Task<List<string>> GetUserRolesAsync(string userId);
        Task LogAuditAsync(string userId, AuditAction action, string tableName, int? recordId = null, string? details = null, string? oldValues = null, string? newValues = null, string? ipAddress = null, string? userAgent = null, string? module = null);
    }
}
