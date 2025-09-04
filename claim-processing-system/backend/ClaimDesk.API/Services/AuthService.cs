using Microsoft.EntityFrameworkCore;
using ClaimDesk.API.Data;
using ClaimDesk.API.Models;
using System.Text.Json;

namespace ClaimDesk.API.Services
{
    public class AuthService : IAuthService
    {
        private readonly ClaimDeskDbContext _context;
        private readonly ILogger<AuthService> _logger;

        public AuthService(ClaimDeskDbContext context, ILogger<AuthService> logger)
        {
            _context = context;
            _logger = logger;
        }

        public async Task<User?> GetUserByEmailAsync(string email)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.Email == email && u.IsActive);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by email: {Email}", email);
                throw;
            }
        }

        public async Task<User?> GetUserByAzureAdObjectIdAsync(string azureAdObjectId)
        {
            try
            {
                return await _context.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .ThenInclude(r => r.RolePermissions)
                    .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.AzureAdObjectId == azureAdObjectId && u.IsActive);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user by Azure AD Object ID: {ObjectId}", azureAdObjectId);
                throw;
            }
        }

        public async Task<User> CreateUserAsync(User user)
        {
            try
            {
                user.CreatedAt = DateTime.UtcNow;
                user.UpdatedAt = DateTime.UtcNow;
                
                _context.Users.Add(user);
                await _context.SaveChangesAsync();
                
                await LogAuditAsync(user.Id, AuditAction.Create, "Users", null, 
                    $"User created: {user.Id}", null, JsonSerializer.Serialize(user), module: "auth");
                
                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user: {Email}", user.Email);
                throw;
            }
        }

        public async Task<User> UpdateUserAsync(User user)
        {
            try
            {
                var existingUser = await _context.Users.FindAsync(user.Id);
                if (existingUser == null)
                    throw new ArgumentException("User not found");

                var oldValues = JsonSerializer.Serialize(existingUser);
                
                existingUser.Email = user.Email;
                existingUser.Name = user.Name;
                existingUser.AzureAdObjectId = user.AzureAdObjectId;
                existingUser.IsActive = user.IsActive;
                existingUser.UpdatedAt = DateTime.UtcNow;
                
                await _context.SaveChangesAsync();
                
                await LogAuditAsync(user.Id, AuditAction.Update, "Users", null, 
                    $"User updated: {user.Id}", oldValues, JsonSerializer.Serialize(existingUser), module: "auth");
                
                return existingUser;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user: {UserId}", user.Id);
                throw;
            }
        }

        public async Task<bool> ValidateUserPermissionAsync(string userId, string permission)
        {
            try
            {
                var hasPermission = await _context.Users
                    .Where(u => u.Id == userId && u.IsActive)
                    .SelectMany(u => u.UserRoles)
                    .Where(ur => ur.IsActive)
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Where(rp => rp.IsActive)
                    .AnyAsync(rp => rp.Permission.Name == permission && rp.Permission.IsActive);

                return hasPermission;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating user permission: UserId={UserId}, Permission={Permission}", userId, permission);
                return false;
            }
        }

        public async Task<List<string>> GetUserPermissionsAsync(string userId)
        {
            try
            {
                var permissions = await _context.Users
                    .Where(u => u.Id == userId && u.IsActive)
                    .SelectMany(u => u.UserRoles)
                    .Where(ur => ur.IsActive)
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Where(rp => rp.IsActive)
                    .Select(rp => rp.Permission.Name)
                    .Where(p => !string.IsNullOrEmpty(p))
                    .Distinct()
                    .ToListAsync();

                return permissions;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user permissions: UserId={UserId}", userId);
                return new List<string>();
            }
        }

        public async Task<List<string>> GetUserRolesAsync(string userId)
        {
            try
            {
                var roles = await _context.Users
                    .Where(u => u.Id == userId && u.IsActive)
                    .SelectMany(u => u.UserRoles)
                    .Where(ur => ur.IsActive)
                    .Select(ur => ur.Role.Name)
                    .Where(r => !string.IsNullOrEmpty(r))
                    .ToListAsync();

                return roles;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user roles: UserId={UserId}", userId);
                return new List<string>();
            }
        }

        public async Task LogAuditAsync(string userId, AuditAction action, string tableName, int? recordId = null, 
            string? details = null, string? oldValues = null, string? newValues = null, 
            string? ipAddress = null, string? userAgent = null, string? module = null)
        {
            try
            {
                var auditLog = new AuditLog
                {
                    UserId = userId,
                    Action = action,
                    TableName = tableName,
                    RecordId = recordId,
                    Details = details,
                    OldValues = oldValues,
                    NewValues = newValues,
                    IpAddress = ipAddress,
                    UserAgent = userAgent,
                    Module = module,
                    CreatedAt = DateTime.UtcNow
                };

                _context.AuditLogs.Add(auditLog);
                await _context.SaveChangesAsync();

                _logger.LogInformation("Audit log created: UserId={UserId}, Action={Action}, Table={Table}, RecordId={RecordId}",
                    userId, action, tableName, recordId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating audit log: UserId={UserId}, Action={Action}, Table={Table}",
                    userId, action, tableName);
                // Don't throw here to avoid breaking the main operation
            }
        }
    }
}
