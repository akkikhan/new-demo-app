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

            // Fallback: resolve user by email if ID claim is missing/empty (legacy/demo users)
            if (string.IsNullOrEmpty(userId))
            {
                var email = context.User.FindFirst(ClaimTypes.Email)?.Value;
                if (!string.IsNullOrWhiteSpace(email))
                {
                    try
                    {
                        var user = await _authService.GetUserByEmailAsync(email);
                        if (user != null && !string.IsNullOrWhiteSpace(user.Id))
                        {
                            userId = user.Id;
                        }
                    }
                    catch
                    {
                        // ignore, will fail authorization below
                    }
                }

                if (string.IsNullOrEmpty(userId))
                {
                    return; // still no user id, cannot authorize
                }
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
