using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using ClaimDesk.API.Services;
using ClaimDesk.API.Models;
using SecurityClaim = System.Security.Claims.Claim;

namespace ClaimDesk.API.Authentication
{
    public class AzureAdClaimsTransformation : IClaimsTransformation
    {
        private readonly IAuthService _authService;
        private readonly ILogger<AzureAdClaimsTransformation> _logger;

        public AzureAdClaimsTransformation(IAuthService authService, ILogger<AzureAdClaimsTransformation> logger)
        {
            _authService = authService;
            _logger = logger;
        }

        public async Task<ClaimsPrincipal> TransformAsync(ClaimsPrincipal principal)
        {
            // If UserId already present, nothing to do
            if (principal.HasClaim(c => c.Type == "UserId"))
                return principal;

            var identity = principal.Identity as ClaimsIdentity;
            if (identity == null || !identity.IsAuthenticated)
                return principal;

            var oid = principal.FindFirst("oid")?.Value // Azure AD Object Id
                      ?? principal.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            var email = principal.FindFirst("preferred_username")?.Value
                        ?? principal.FindFirst(ClaimTypes.Email)?.Value;
            var name = principal.FindFirst("name")?.Value
                       ?? principal.FindFirst(ClaimTypes.Name)?.Value
                       ?? email ?? "Azure AD User";

            if (string.IsNullOrEmpty(oid))
                return principal;

            try
            {
                var user = await _authService.GetUserByAzureAdObjectIdAsync(oid);
                if (user == null)
                {
                    user = new User
                    {
                        Id = Guid.NewGuid().ToString(),
                        AzureAdObjectId = oid,
                        Email = email ?? $"{oid}@unknown.local",
                        Name = name ?? "Azure AD User",
                        IsActive = true,
                        CreatedAt = DateTime.UtcNow,
                        UpdatedAt = DateTime.UtcNow
                    };
                    await _authService.CreateUserAsync(user);
                }

                identity.AddClaim(new SecurityClaim("UserId", user.Id));
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error transforming Azure AD claims");
            }

            return principal;
        }
    }
}
