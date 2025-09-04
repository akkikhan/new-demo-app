using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using ClaimDesk.API.Services;

namespace ClaimDesk.API.Authorization
{
    public class PermissionAuthorizationHandler : AuthorizationHandler<PermissionRequirement>
    {
        private readonly IAuthService _authService;
        private readonly ILogger<PermissionAuthorizationHandler> _logger;

        public PermissionAuthorizationHandler(IAuthService authService, ILogger<PermissionAuthorizationHandler> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        protected override async Task HandleRequirementAsync(AuthorizationHandlerContext context, PermissionRequirement requirement)
        {
            var userId = context.User.FindFirst("UserId")?.Value
                        ?? context.User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (string.IsNullOrEmpty(userId))
            {
                return; // no user id
            }

            try
            {
                var hasPermission = await _authService.ValidateUserPermissionAsync(userId, requirement.PermissionName);
                if (hasPermission)
                {
                    context.Succeed(requirement);
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during permission check: UserId={UserId}, Permission={Permission}", userId, requirement.PermissionName);
            }
        }
    }
}

