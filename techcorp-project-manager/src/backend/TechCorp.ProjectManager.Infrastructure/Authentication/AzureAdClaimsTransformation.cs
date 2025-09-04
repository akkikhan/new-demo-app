using Microsoft.AspNetCore.Authentication;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System.Security.Claims;
using TechCorp.ProjectManager.Infrastructure.Data;
using TechCorp.ProjectManager.Infrastructure.Services;

namespace TechCorp.ProjectManager.Infrastructure.Authentication;

public class AzureAdClaimsTransformation : IClaimsTransformation
{
    private readonly ApplicationDbContext _context;
    private readonly IAzureAdService _azureAdService;
    private readonly ILogger<AzureAdClaimsTransformation> _logger;

    public AzureAdClaimsTransformation(
        ApplicationDbContext context,
        IAzureAdService azureAdService,
        ILogger<AzureAdClaimsTransformation> logger)
    {
        _context = context;
        _azureAdService = azureAdService;
        _logger = logger;
    }

    public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
    {
        try
        {
            // Skip transformation if already processed
            if (principal.HasClaim("app_roles_loaded", "true"))
            {
                return principal;
            }

            var claimsIdentity = (ClaimsIdentity)principal.Identity!;

            // Get or create user from Azure AD claims
            var user = await _azureAdService.GetOrCreateUserFromClaimsAsync(principal);
            
            if (user == null)
            {
                _logger.LogWarning("Could not get or create user from Azure AD claims");
                return principal;
            }

            // Add user ID claim
            claimsIdentity.AddClaim(new Claim("user_id", user.Id.ToString()));

            // Get user roles and permissions from database
            var userRoles = await _context.UserRoles
                .Where(ur => ur.UserId == user.Id)
                .Include(ur => ur.Role)
                .ThenInclude(r => r.RolePermissions)
                .ThenInclude(rp => rp.Permission)
                .ToListAsync();

            // Add role claims
            foreach (var userRole in userRoles)
            {
                claimsIdentity.AddClaim(new Claim(ClaimTypes.Role, userRole.Role.Name));
                claimsIdentity.AddClaim(new Claim("roles", userRole.Role.Name));

                // Add permission claims
                foreach (var rolePermission in userRole.Role.RolePermissions)
                {
                    claimsIdentity.AddClaim(new Claim("permissions", rolePermission.Permission.Name));
                }
            }

            // Add user info claims
            claimsIdentity.AddClaim(new Claim("full_name", $"{user.FirstName} {user.LastName}"));
            claimsIdentity.AddClaim(new Claim("department", user.Department ?? ""));
            claimsIdentity.AddClaim(new Claim("job_title", user.JobTitle ?? ""));

            // Mark as processed
            claimsIdentity.AddClaim(new Claim("app_roles_loaded", "true"));

            _logger.LogDebug("Transformed claims for user {Email} with {RoleCount} roles and {PermissionCount} permissions",
                user.Email, userRoles.Count, userRoles.SelectMany(ur => ur.Role.RolePermissions).Count());

            return principal;
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error transforming Azure AD claims");
            return principal;
        }
    }
}
