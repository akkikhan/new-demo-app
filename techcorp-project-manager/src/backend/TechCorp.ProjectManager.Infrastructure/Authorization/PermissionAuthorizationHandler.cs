using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace TechCorp.ProjectManager.Infrastructure.Authorization;

public class PermissionRequirement : IAuthorizationRequirement
{
    public string Permission { get; }

    public PermissionRequirement(string permission)
    {
        Permission = permission;
    }
}

public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        PermissionRequirement requirement)
    {
        // Check if user has the required permission
        if (context.User.HasClaim("permissions", requirement.Permission))
        {
            context.Succeed(requirement);
        }

        return Task.CompletedTask;
    }
}

public class RoleOrPermissionRequirement : IAuthorizationRequirement
{
    public string[] Roles { get; }
    public string[] Permissions { get; }

    public RoleOrPermissionRequirement(string[] roles, string[] permissions)
    {
        Roles = roles ?? Array.Empty<string>();
        Permissions = permissions ?? Array.Empty<string>();
    }
}

public class RoleOrPermissionAuthorizationHandler : AuthorizationHandler<RoleOrPermissionRequirement>
{
    protected override Task HandleRequirementAsync(
        AuthorizationHandlerContext context,
        RoleOrPermissionRequirement requirement)
    {
        // Check if user has any of the required roles
        if (requirement.Roles.Any(role => context.User.IsInRole(role)))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        // Check if user has any of the required permissions
        if (requirement.Permissions.Any(permission => 
            context.User.HasClaim("permissions", permission)))
        {
            context.Succeed(requirement);
            return Task.CompletedTask;
        }

        return Task.CompletedTask;
    }
}

// Extension methods for easier use
public static class AuthorizationPolicyBuilderExtensions
{
    public static AuthorizationPolicyBuilder RequirePermission(
        this AuthorizationPolicyBuilder builder, 
        string permission)
    {
        return builder.AddRequirements(new PermissionRequirement(permission));
    }

    public static AuthorizationPolicyBuilder RequireRoleOrPermission(
        this AuthorizationPolicyBuilder builder,
        string[] roles,
        string[] permissions)
    {
        return builder.AddRequirements(new RoleOrPermissionRequirement(roles, permissions));
    }
}
