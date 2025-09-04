using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClaimDesk.API.Data;
using ClaimDesk.API.Models;
using ClaimDesk.API.DTOs;
using ClaimDesk.API.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace ClaimDesk.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class UsersController : ControllerBase
    {
        private readonly ClaimDeskDbContext _context;
        private readonly IAuthService _authService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<UsersController> _logger;

        public UsersController(ClaimDeskDbContext context, IAuthService authService,
            INotificationService notificationService, ILogger<UsersController> logger)
        {
            _context = context;
            _authService = authService;
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Policy = "rbac.users.view")]
        public async Task<ActionResult<PagedResult<UserDto>>> GetUsers(
            [FromQuery] int page = 1, 
            [FromQuery] int pageSize = 10,
            [FromQuery] string? search = null,
            [FromQuery] string? role = null,
            [FromQuery] bool? isActive = null)
        {
            try
            {
                var query = _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(search))
                {
                    query = query.Where(u => 
                        u.Name.Contains(search) || 
                        u.Email.Contains(search));
                }

                if (!string.IsNullOrEmpty(role))
                {
                    query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name == role));
                }

                if (isActive.HasValue)
                {
                    query = query.Where(u => u.IsActive == isActive.Value);
                }

                var totalCount = await query.CountAsync();

                var users = await query
                    .OrderBy(u => u.Name)
                    .Skip((page - 1) * pageSize)
                    .Take(pageSize)
                    .Select(u => new UserDto
                    {
                        Id = u.Id,
                        Name = u.Name,
                        Email = u.Email,
                        IsActive = u.IsActive,
                        CreatedAt = u.CreatedAt,
                        LastLoginAt = u.LastLoginAt,
                        Roles = u.UserRoles.Select(ur => ur.Role.Name).ToList()
                    })
                    .ToListAsync();

                var result = new PagedResult<UserDto>
                {
                    Items = users,
                    TotalCount = totalCount,
                    Page = page,
                    PageSize = pageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / pageSize)
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving users");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "rbac.users.view")]
        public async Task<ActionResult<UserDetailDto>> GetUser(string id)
        {
            try
            {
                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                            .ThenInclude(r => r.RolePermissions)
                                .ThenInclude(rp => rp.Permission)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                    return NotFound();

                var userDto = new UserDetailDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    AzureAdObjectId = user.AzureAdObjectId,
                    Roles = user.UserRoles.Select(ur => new RoleDto
                    {
                        Id = ur.Role.Id,
                        Name = ur.Role.Name,
                        Description = ur.Role.Description,
                        Module = ur.Role.Module,
                        Permissions = ur.Role.RolePermissions.Select(rp => new PermissionDto
                        {
                            Id = rp.Permission.Id,
                            Name = rp.Permission.Name,
                            Description = rp.Permission.Description,
                            Module = rp.Permission.Module,
                            Action = rp.Permission.Action
                        }).ToList()
                    }).ToList()
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        [Authorize(Policy = "rbac.users.create")]
        public async Task<ActionResult<UserDto>> CreateUser([FromBody] CreateUserDto createUserDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                // Check if user already exists
                var existingUser = await _context.Users.FirstOrDefaultAsync(u => u.Email == createUserDto.Email);
                if (existingUser != null)
                    return BadRequest("User with this email already exists");

                var user = new User
                {
                    Id = Guid.NewGuid().ToString(),
                    Name = createUserDto.Name,
                    Email = createUserDto.Email,
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                _context.Users.Add(user);

                // Assign roles
                if (createUserDto.RoleIds != null && createUserDto.RoleIds.Any())
                {
                    var validRoles = await _context.Roles
                        .Where(r => createUserDto.RoleIds.Contains(r.Id))
                        .ToListAsync();

                    foreach (var role in validRoles)
                    {
                        _context.UserRoles.Add(new UserRole
                        {
                            UserId = user.Id,
                            RoleId = role.Id,
                            AssignedAt = DateTime.UtcNow
                        });
                    }
                }

                await _context.SaveChangesAsync();

                // Log audit
                await _authService.LogAuditAsync(currentUserId, AuditAction.Create,
                    $"Created user {user.Email} with roles: {string.Join(", ", createUserDto.RoleIds ?? new List<int>())}");

                // Send welcome email
                await _notificationService.SendEmailAsync(
                    user.Email,
                    "Welcome to ClaimDesk",
                    $"Your account has been created. You can now access the ClaimDesk system.",
                    user.Id, null, "users");

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    Roles = createUserDto.RoleIds?.Select(id => 
                        _context.Roles.FirstOrDefault(r => r.Id == id)?.Name ?? "Unknown").ToList() ?? new List<string>()
                };

                return CreatedAtAction(nameof(GetUser), new { id = user.Id }, userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating user");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "rbac.users.edit")]
        public async Task<ActionResult<UserDto>> UpdateUser(string id, [FromBody] UpdateUserDto updateUserDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                    return NotFound();

                var changes = new List<string>();

                // Update basic info
                if (!string.IsNullOrEmpty(updateUserDto.Name) && user.Name != updateUserDto.Name)
                {
                    changes.Add($"Name: {user.Name} → {updateUserDto.Name}");
                    user.Name = updateUserDto.Name;
                }

                if (!string.IsNullOrEmpty(updateUserDto.Email) && user.Email != updateUserDto.Email)
                {
                    // Check if new email is already taken
                    var emailExists = await _context.Users.AnyAsync(u => u.Email == updateUserDto.Email && u.Id != id);
                    if (emailExists)
                        return BadRequest("Email is already taken");

                    changes.Add($"Email: {user.Email} → {updateUserDto.Email}");
                    user.Email = updateUserDto.Email;
                }

                if (updateUserDto.IsActive.HasValue && user.IsActive != updateUserDto.IsActive.Value)
                {
                    changes.Add($"Status: {(user.IsActive ? "Active" : "Inactive")} → {(updateUserDto.IsActive.Value ? "Active" : "Inactive")}");
                    user.IsActive = updateUserDto.IsActive.Value;
                }

                // Update roles
                if (updateUserDto.RoleIds != null)
                {
                    var currentRoleIds = user.UserRoles.Select(ur => ur.RoleId).ToList();
                    var newRoleIds = updateUserDto.RoleIds.ToList();

                    if (!currentRoleIds.SequenceEqual(newRoleIds))
                    {
                        // Remove existing roles
                        var rolesToRemove = user.UserRoles.ToList();
                        _context.UserRoles.RemoveRange(rolesToRemove);

                        // Add new roles
                        var validRoles = await _context.Roles
                            .Where(r => newRoleIds.Contains(r.Id))
                            .ToListAsync();

                        foreach (var role in validRoles)
                        {
                            _context.UserRoles.Add(new UserRole
                            {
                                UserId = user.Id,
                                RoleId = role.Id,
                                AssignedAt = DateTime.UtcNow
                            });
                        }

                        var oldRoles = string.Join(", ", currentRoleIds);
                        var newRoles = string.Join(", ", newRoleIds);
                        changes.Add($"Roles: [{oldRoles}] → [{newRoles}]");
                    }
                }

                if (changes.Any())
                {
                    await _context.SaveChangesAsync();

                    // Log audit
                    await _authService.LogAuditAsync(currentUserId, AuditAction.Update,
                        $"Updated user {user.Email}: {string.Join(", ", changes)}");

                    // Send notification for status changes
                    if (changes.Any(c => c.Contains("Status")))
                    {
                        var status = user.IsActive ? "activated" : "deactivated";
                        await _notificationService.SendEmailAsync(
                            user.Email,
                            "Account Status Update",
                            $"Your account has been {status}.",
                            user.Id, null, "users");
                    }
                }

                // Reload user with updated roles
                user = await _context.Users
                    .Include(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
                    .FirstOrDefaultAsync(u => u.Id == id);

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt,
                    Roles = user.UserRoles.Select(ur => ur.Role.Name).ToList()
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating user {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "rbac.users.delete")]
        public async Task<ActionResult> DeleteUser(string id)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                // Prevent self-deletion
                if (currentUserId == id)
                    return BadRequest("Cannot delete your own account");

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == id);
                if (user == null)
                    return NotFound();

                // Soft delete - deactivate instead of actual deletion
                user.IsActive = false;
                await _context.SaveChangesAsync();

                // Log audit
                await _authService.LogAuditAsync(currentUserId, AuditAction.Delete,
                    $"Deactivated user {user.Email}");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting user {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("roles")]
        public async Task<ActionResult<List<RoleDto>>> GetRoles()
        {
            try
            {
                var roles = await _context.Roles
                    .Include(r => r.RolePermissions)
                        .ThenInclude(rp => rp.Permission)
                    .Select(r => new RoleDto
                    {
                        Id = r.Id,
                        Name = r.Name,
                        Description = r.Description,
                        Module = r.Module,
                        Permissions = r.RolePermissions.Select(rp => new PermissionDto
                        {
                            Id = rp.Permission.Id,
                            Name = rp.Permission.Name,
                            Description = rp.Permission.Description,
                            Module = rp.Permission.Module,
                            Action = rp.Permission.Action
                        }).ToList()
                    })
                    .ToListAsync();

                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving roles");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("{id}/assign-roles")]
        [Authorize(Policy = "rbac.roles.edit")]
        public async Task<ActionResult> AssignRoles(string id, [FromBody] AssignRolesDto assignRolesDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var user = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Id == id);

                if (user == null)
                    return NotFound();

                // Remove existing roles
                var existingUserRoles = user.UserRoles.ToList();
                _context.UserRoles.RemoveRange(existingUserRoles);

                // Add new roles
                var validRoles = await _context.Roles
                    .Where(r => assignRolesDto.RoleIds.Contains(r.Id))
                    .ToListAsync();

                foreach (var role in validRoles)
                {
                    _context.UserRoles.Add(new UserRole
                    {
                        UserId = user.Id,
                        RoleId = role.Id,
                        AssignedAt = DateTime.UtcNow
                    });
                }

                await _context.SaveChangesAsync();

                // Log audit
                await _authService.LogAuditAsync(currentUserId, AuditAction.Update,
                    $"Assigned roles to user {user.Email}: {string.Join(", ", validRoles.Select(r => r.Name))}");

                // Send notification
                await _notificationService.SendEmailAsync(
                    user.Email,
                    "Role Assignment Update",
                    $"Your role assignments have been updated.",
                    user.Id, null, "users");

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning roles to user {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}/permissions")]
        public async Task<ActionResult<List<string>>> GetUserPermissions(string id)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();
                
                // Users can view their own permissions, or admin can view any user's permissions
                if (currentUserId != id && !await _authService.ValidateUserPermissionAsync(currentUserId, "ViewUsers"))
                    return Forbid();

                var permissions = await _context.Users
                    .Where(u => u.Id == id)
                    .SelectMany(u => u.UserRoles)
                    .SelectMany(ur => ur.Role.RolePermissions)
                    .Select(rp => rp.Permission.Name)
                    .Distinct()
                    .ToListAsync();

                return Ok(permissions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user permissions {UserId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("me")]
        public async Task<ActionResult<UserDetailDto>> GetCurrentUser()
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                return await GetUser(currentUserId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving current user profile");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("me")]
        public async Task<ActionResult<UserDto>> UpdateCurrentUser([FromBody] UpdateProfileDto updateProfileDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);
                if (user == null)
                    return NotFound();

                var changes = new List<string>();

                if (!string.IsNullOrEmpty(updateProfileDto.Name) && user.Name != updateProfileDto.Name)
                {
                    changes.Add($"Name: {user.Name} → {updateProfileDto.Name}");
                    user.Name = updateProfileDto.Name;
                }

                if (changes.Any())
                {
                    await _context.SaveChangesAsync();

                    // Log audit
                    await _authService.LogAuditAsync(currentUserId, AuditAction.Update,
                        $"Updated profile: {string.Join(", ", changes)}");
                }

                var userDto = new UserDto
                {
                    Id = user.Id,
                    Name = user.Name,
                    Email = user.Email,
                    IsActive = user.IsActive,
                    CreatedAt = user.CreatedAt,
                    LastLoginAt = user.LastLoginAt
                };

                return Ok(userDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating current user profile");
                return StatusCode(500, "Internal server error");
            }
        }
    }
}
