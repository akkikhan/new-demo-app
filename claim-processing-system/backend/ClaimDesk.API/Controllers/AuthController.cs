using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using ClaimDesk.API.Services;
using ClaimDesk.API.DTOs;
using ClaimDesk.API.Models;
using Microsoft.EntityFrameworkCore;
using ClaimDesk.API.Data;
using SecurityClaim = System.Security.Claims.Claim;

namespace ClaimDesk.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AuthController : ControllerBase
    {
        private readonly IAuthService _authService;
        private readonly INotificationService _notificationService;
        private readonly ClaimDeskDbContext _context;
        private readonly IConfiguration _configuration;
        private readonly ILogger<AuthController> _logger;

        public AuthController(
            IAuthService authService,
            INotificationService notificationService,
            ClaimDeskDbContext context,
            IConfiguration configuration,
            ILogger<AuthController> logger)
        {
            _authService = authService;
            _notificationService = notificationService;
            _context = context;
            _configuration = configuration;
            _logger = logger;
        }

        [HttpPost("login")]
        public async Task<ActionResult<LoginResponse>> Login([FromBody] LoginRequest request)
        {
            try
            {
                var user = await _authService.GetUserByEmailAsync(request.Email);
                
                // For demo purposes, we'll create a demo user if not found
                if (user == null)
                {
                    user = await CreateDemoUser(request.Email);
                }

                if (user == null || !user.IsActive)
                {
                    return Unauthorized(new { message = "Invalid credentials or inactive user" });
                }

                // Repair legacy demo users that were created without an Id
                if (string.IsNullOrWhiteSpace(user.Id))
                {
                    try
                    {
                        var oldId = user.Id; // likely empty
                        var newId = Guid.NewGuid().ToString();

                        // Update related user-role mappings first
                        var linkedRoles = await _context.UserRoles
                            .Where(ur => ur.UserId == oldId)
                            .ToListAsync();
                        foreach (var ur in linkedRoles)
                        {
                            ur.UserId = newId;
                        }

                        // Finally update the user Id
                        user.Id = newId;
                        await _context.SaveChangesAsync();
                    }
                    catch (Exception ex)
                    {
                        _logger.LogWarning(ex, "Failed to repair legacy user id for {Email}", request.Email);
                    }
                }

                var token = GenerateJwtToken(user);
                var permissions = await _authService.GetUserPermissionsAsync(user.Id);
                var roles = await _authService.GetUserRolesAsync(user.Id);

                // Log audit
                await _authService.LogAuditAsync(user.Id, AuditAction.Login, "Users", null, 
                    "User logged in", ipAddress: GetClientIpAddress(), userAgent: GetUserAgent(), module: "auth");

                var response = new LoginResponse
                {
                    Token = token,
                    Expires = DateTime.UtcNow.AddHours(8),
                    User = new UserDto
                    {
                        Id = user.Id,
                        Email = user.Email,
                        Name = user.Name,
                        IsActive = user.IsActive,
                        Roles = roles,
                        Permissions = permissions
                    }
                };

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login for email: {Email}", request.Email);
                return StatusCode(500, new { message = "An error occurred during login" });
            }
        }

        [HttpPost("register")]
        public async Task<ActionResult<LoginResponse>> Register([FromBody] RegisterRequest request)
        {
            try
            {
                // Check if user already exists
                var existingUser = await _authService.GetUserByEmailAsync(request.Email);
                if (existingUser != null)
                {
                    return BadRequest(new { message = "User with this email already exists" });
                }

                // Check if username is taken
                var existingUsername = await _context.Users
                    .FirstOrDefaultAsync(u => u.Username == request.Username);
                if (existingUsername != null)
                {
                    return BadRequest(new { message = "Username is already taken" });
                }

                // Create new user
                var newUser = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = request.Email,
                    Name = $"{request.FirstName} {request.LastName}",
                    Username = request.Username,
                    FirstName = request.FirstName,
                    LastName = request.LastName,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    LastLoginAt = DateTime.UtcNow
                };

                _context.Users.Add(newUser);
                await _context.SaveChangesAsync();

                // Generate JWT token
                var token = GenerateJwtToken(newUser);

                var response = new LoginResponse
                {
                    Token = token,
                    Expires = DateTime.UtcNow.AddHours(24),
                    User = new UserDto
                    {
                        Id = newUser.Id,
                        Email = newUser.Email,
                        Name = newUser.Name,
                        IsActive = newUser.IsActive
                    }
                };

                // Log registration
                _logger.LogInformation("User registered successfully: {Email}", request.Email);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration for email: {Email}", request.Email);
                return StatusCode(500, new { message = "An error occurred during registration" });
            }
        }

        [HttpPost("logout")]
        [Authorize]
        public async Task<ActionResult> Logout()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (!string.IsNullOrEmpty(userId))
                {
                    await _authService.LogAuditAsync(userId, AuditAction.Logout, "Users", null, 
                        "User logged out", ipAddress: GetClientIpAddress(), userAgent: GetUserAgent(), module: "auth");
                }

                return Ok(new { message = "Logged out successfully" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout");
                return StatusCode(500, new { message = "An error occurred during logout" });
            }
        }

        [HttpGet("profile")]
        [Authorize]
        public async Task<ActionResult<UserDto>> GetProfile()
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var user = await _context.Users
                    .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == userId);

                if (user == null)
                    return NotFound();

                var permissions = await _authService.GetUserPermissionsAsync(user.Id);
                var roles = await _authService.GetUserRolesAsync(user.Id);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    IsActive = user.IsActive,
                    Roles = roles,
                    Permissions = permissions
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting user profile");
                return StatusCode(500, new { message = "An error occurred while getting profile" });
            }
        }

        [HttpPut("profile")]
        [Authorize]
        public async Task<ActionResult<UserDto>> UpdateProfile([FromBody] UpdateUserRequest request)
        {
            try
            {
                var userId = GetCurrentUserId();
                if (string.IsNullOrEmpty(userId))
                    return Unauthorized();

                var user = await _context.Users.FindAsync(userId);
                if (user == null)
                    return NotFound();

                user.Name = request.Name;
                user.UpdatedAt = DateTime.UtcNow;

                await _authService.UpdateUserAsync(user);

                var permissions = await _authService.GetUserPermissionsAsync(user.Id);
                var roles = await _authService.GetUserRolesAsync(user.Id);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Email = user.Email,
                    Name = user.Name,
                    IsActive = user.IsActive,
                    Roles = roles,
                    Permissions = permissions
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user profile");
                return StatusCode(500, new { message = "An error occurred while updating profile" });
            }
        }

        [HttpGet("demo-users")]
        public ActionResult<List<object>> GetDemoUsers()
        {
            var demoUsers = new List<object>
            {
                new { Email = "admin@techcorp.com", Role = "SuperAdmin", Description = "Full system access" },
                new { Email = "manager@techcorp.com", Role = "ClaimsManager", Description = "Can manage and approve claims" },
                new { Email = "processor@techcorp.com", Role = "ClaimsProcessor", Description = "Can process claims" },
                new { Email = "user@techcorp.com", Role = "Submitter", Description = "Can submit claims" }
            };

            return Ok(demoUsers);
        }

        private async Task<User?> CreateDemoUser(string email)
        {
            try
            {
                // Create demo users based on email patterns
                // Assign a real ID so JWT carries a usable NameIdentifier/UserId
                var user = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Email = email,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                if (email.StartsWith("admin"))
                {
                    user.Name = "System Administrator";
                }
                else if (email.StartsWith("manager"))
                {
                    user.Name = "Claims Manager";
                }
                else if (email.StartsWith("processor"))
                {
                    user.Name = "Claims Processor";
                }
                else
                {
                    user.Name = "Demo User";
                }

                _context.Users.Add(user);
                await _context.SaveChangesAsync();

                // Assign default role based on email
                // Administrator (1), Claims Adjuster (2), Customer (3)
                int roleId = email.StartsWith("admin") ? 1 :
                             (email.StartsWith("manager") || email.StartsWith("processor")) ? 2 : 3;

                var userRole = new UserRole
                {
                    UserId = user.Id,
                    RoleId = roleId,
                    AssignedAt = DateTime.UtcNow,
                    IsActive = true
                };

                _context.UserRoles.Add(userRole);
                await _context.SaveChangesAsync();

                // Send welcome email
                await _notificationService.SendEmailAsync(
                    user.Email,
                    "Welcome to ClaimDesk",
                    $"Hello {user.Name},\n\nWelcome to ClaimDesk! Your account has been created successfully.\n\nBest regards,\nClaimDesk Team",
                    user.Id,
                    module: "auth"
                );

                return user;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating demo user: {Email}", email);
                return null;
            }
        }

        private string GenerateJwtToken(User user)
        {
            var jwtSettings = _configuration.GetSection("JwtSettings");
            var key = Encoding.ASCII.GetBytes(jwtSettings["SecretKey"] ?? "your-256-bit-secret-key-here-make-it-long-enough-for-security");
            
            var tokenHandler = new JwtSecurityTokenHandler();
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[]
                {
                    new SecurityClaim(ClaimTypes.NameIdentifier, user.Id),
                    new SecurityClaim(ClaimTypes.Email, user.Email),
                    new SecurityClaim(ClaimTypes.Name, user.Name),
                    new SecurityClaim("UserId", user.Id)
                }),
                Expires = DateTime.UtcNow.AddHours(8),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
                Issuer = jwtSettings["Issuer"] ?? "ClaimDesk",
                Audience = jwtSettings["Audience"] ?? "ClaimDesk-Users"
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        private string? GetCurrentUserId()
        {
            return User.FindFirst("UserId")?.Value ?? User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        }

        private string? GetClientIpAddress()
        {
            return HttpContext.Connection.RemoteIpAddress?.ToString();
        }

        private string? GetUserAgent()
        {
            return HttpContext.Request.Headers["User-Agent"].FirstOrDefault();
        }
    }
}
