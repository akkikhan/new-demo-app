using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Microsoft.Graph;
using Microsoft.Graph.Models;
using Microsoft.Identity.Web;
using System.Security.Claims;
using TechCorp.ProjectManager.Domain.Entities;
using TechCorp.ProjectManager.Infrastructure.Data;

namespace TechCorp.ProjectManager.Infrastructure.Services;

public interface IAzureAdService
{
    Task<TechCorp.ProjectManager.Domain.Entities.User?> GetOrCreateUserFromClaimsAsync(ClaimsPrincipal claimsPrincipal);
    Task<List<string>> GetUserRolesFromGraphAsync(string objectId);
    Task<Microsoft.Graph.Models.User?> GetGraphUserAsync(string objectId);
    Task SyncUserRolesAsync(TechCorp.ProjectManager.Domain.Entities.User user, List<string> azureAdRoles);
}

public class AzureAdService : IAzureAdService
{
    private readonly ApplicationDbContext _context;
    private readonly GraphServiceClient _graphServiceClient;
    private readonly ILogger<AzureAdService> _logger;
    private readonly IConfiguration _configuration;

    public AzureAdService(
        ApplicationDbContext context,
        GraphServiceClient graphServiceClient,
        ILogger<AzureAdService> logger,
        IConfiguration configuration)
    {
        _context = context;
        _graphServiceClient = graphServiceClient;
        _logger = logger;
        _configuration = configuration;
    }

    public async Task<TechCorp.ProjectManager.Domain.Entities.User?> GetOrCreateUserFromClaimsAsync(ClaimsPrincipal claimsPrincipal)
    {
        try
        {
            var objectId = claimsPrincipal.GetObjectId();
            var email = claimsPrincipal.FindFirst(ClaimTypes.Email)?.Value ??
                       claimsPrincipal.FindFirst("preferred_username")?.Value;
            var firstName = claimsPrincipal.FindFirst(ClaimTypes.GivenName)?.Value ?? "";
            var lastName = claimsPrincipal.FindFirst(ClaimTypes.Surname)?.Value ?? "";

            if (string.IsNullOrEmpty(objectId) || string.IsNullOrEmpty(email))
            {
                _logger.LogWarning("Missing required claims: ObjectId={ObjectId}, Email={Email}", objectId, email);
                return null;
            }

            // Check if user exists by Azure AD Object ID
            var existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.AzureAdId == objectId);

            if (existingUser != null)
            {
                // Update last login
                existingUser.LastLoginDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return existingUser;
            }

            // Check if user exists by email (for migration scenarios)
            existingUser = await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);

            if (existingUser != null)
            {
                // Link Azure AD Object ID to existing user
                existingUser.AzureAdId = objectId;
                existingUser.LastLoginDate = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return existingUser;
            }

            // Create new user
            var newUser = new TechCorp.ProjectManager.Domain.Entities.User
            {
                AzureAdId = objectId,
                Email = email,
                FirstName = firstName,
                LastName = lastName,
                IsActive = true,
                LastLoginDate = DateTime.UtcNow
            };

            _context.Users.Add(newUser);

            // Assign default role (Developer) to new users
            var defaultRole = await _context.Roles
                .FirstOrDefaultAsync(r => r.Name == "Developer");

            if (defaultRole != null)
            {
                var userRole = new UserRole
                {
                    UserId = newUser.Id,
                    RoleId = defaultRole.Id,
                    AssignedDate = DateTime.UtcNow
                };
                _context.UserRoles.Add(userRole);
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Created new user from Azure AD: {Email} ({ObjectId})", email, objectId);

            return newUser;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating user from Azure AD claims");
            return null;
        }
    }

    public async Task<List<string>> GetUserRolesFromGraphAsync(string objectId)
    {
        try
        {
            var memberOf = await _graphServiceClient.Users[objectId]
                .MemberOf
                .GetAsync();

            var roles = new List<string>();
            
            if (memberOf?.Value != null)
            {
                foreach (var membership in memberOf.Value)
                {
                    if (membership is Group group)
                    {
                        roles.Add(group.DisplayName ?? "");
                    }
                    else if (membership is DirectoryRole role)
                    {
                        roles.Add(role.DisplayName ?? "");
                    }
                }
            }

            return roles.Where(r => !string.IsNullOrEmpty(r)).ToList();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user roles from Graph API for ObjectId: {ObjectId}", objectId);
            return new List<string>();
        }
    }

    public async Task<Microsoft.Graph.Models.User?> GetGraphUserAsync(string objectId)
    {
        try
        {
            return await _graphServiceClient.Users[objectId].GetAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error getting user from Graph API for ObjectId: {ObjectId}", objectId);
            return null;
        }
    }

    public async Task SyncUserRolesAsync(TechCorp.ProjectManager.Domain.Entities.User user, List<string> azureAdRoles)
    {
        try
        {
            // Map Azure AD roles to application roles
            var roleMapping = new Dictionary<string, string>
            {
                { "Project Managers", "ProjectManager" },
                { "Team Leads", "TeamLead" },
                { "Developers", "Developer" },
                { "Clients", "Client" },
                { "System Administrators", "SuperAdmin" }
            };

            var mappedRoles = azureAdRoles
                .Where(azRole => roleMapping.ContainsKey(azRole))
                .Select(azRole => roleMapping[azRole])
                .ToList();

            if (!mappedRoles.Any())
            {
                mappedRoles.Add("Developer"); // Default role
            }

            // Get current user roles
            var currentUserRoles = await _context.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .Include(ur => ur.Role)
                .ToListAsync();

            var currentRoleNames = currentUserRoles.Select(ur => ur.Role.Name).ToList();

            // Remove roles that are no longer assigned
            var rolesToRemove = currentUserRoles
                .Where(ur => !mappedRoles.Contains(ur.Role.Name))
                .ToList();

            foreach (var roleToRemove in rolesToRemove)
            {
                _context.UserRoles.Remove(roleToRemove);
            }

            // Add new roles
            var rolesToAdd = mappedRoles
                .Where(roleName => !currentRoleNames.Contains(roleName))
                .ToList();

            foreach (var roleName in rolesToAdd)
            {
                var role = await _context.Roles
                    .FirstOrDefaultAsync(r => r.Name == roleName);

                if (role != null)
                {
                    var userRole = new UserRole
                    {
                        UserId = user.Id,
                        RoleId = role.Id,
                        AssignedDate = DateTime.UtcNow
                    };
                    _context.UserRoles.Add(userRole);
                }
            }

            await _context.SaveChangesAsync();
            _logger.LogInformation("Synced roles for user {Email}: {Roles}", user.Email, string.Join(", ", mappedRoles));
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error syncing user roles for {Email}", user.Email);
        }
    }
}
