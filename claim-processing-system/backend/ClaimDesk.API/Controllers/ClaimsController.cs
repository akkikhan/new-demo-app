using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ClaimDesk.API.Data;
using ClaimDesk.API.Models;
using ClaimDesk.API.DTOs;
using ClaimDesk.API.Services;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;
using SecurityClaim = System.Security.Claims.Claim;

namespace ClaimDesk.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ClaimsController : ControllerBase
    {
        private readonly ClaimDeskDbContext _context;
        private readonly IAuthService _authService;
        private readonly INotificationService _notificationService;
        private readonly ILogger<ClaimsController> _logger;

        public ClaimsController(ClaimDeskDbContext context, IAuthService authService, 
            INotificationService notificationService, ILogger<ClaimsController> logger)
        {
            _context = context;
            _authService = authService;
            _notificationService = notificationService;
            _logger = logger;
        }

        [HttpGet]
        [Authorize(Policy = "claims.view")]
        public async Task<ActionResult<PagedResult<ClaimDto>>> GetClaims(
            [FromQuery] ClaimFilterDto filter)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                // Restrict non-privileged users to their own claims
                var canViewAll = await _authService.ValidateUserPermissionAsync(currentUserId, "claims.assign")
                                 || await _authService.ValidateUserPermissionAsync(currentUserId, "claims.approve")
                                 || await _authService.ValidateUserPermissionAsync(currentUserId, "rbac.users.view");

                // Build query
                var query = _context.Claims
                    .Include(c => c.CreatedByUser)
                    .Include(c => c.AssignedToUser)
                    .Include(c => c.Documents)
                    .Include(c => c.Comments)
                    .AsQueryable();

                // Apply filters
                if (!string.IsNullOrEmpty(filter.Status))
                {
                    var statusStr = filter.Status;
                    if (string.Equals(statusStr, "new", StringComparison.OrdinalIgnoreCase))
                        statusStr = ClaimStatus.Submitted.ToString();
                    if (string.Equals(statusStr, "inreview", StringComparison.OrdinalIgnoreCase) || string.Equals(statusStr, "in review", StringComparison.OrdinalIgnoreCase))
                        statusStr = ClaimStatus.UnderReview.ToString();
                    if (string.Equals(statusStr, "inforequested", StringComparison.OrdinalIgnoreCase) || string.Equals(statusStr, "info requested", StringComparison.OrdinalIgnoreCase))
                        statusStr = ClaimStatus.InfoRequested.ToString();

                    if (Enum.TryParse<ClaimStatus>(statusStr, out var status))
                        query = query.Where(c => c.Status == status);
                }

                if (!string.IsNullOrEmpty(filter.Priority))
                {
                    if (Enum.TryParse<ClaimPriority>(filter.Priority, out var priority))
                        query = query.Where(c => c.Priority == priority);
                }

                if (!string.IsNullOrEmpty(filter.Type))
                {
                    if (Enum.TryParse<ClaimType>(filter.Type, out var type))
                        query = query.Where(c => c.Type == type);
                }

                if (!string.IsNullOrEmpty(filter.AssignedTo))
                    query = query.Where(c => c.AssignedToUserId == filter.AssignedTo);

                if (!string.IsNullOrEmpty(filter.CreatedBy))
                    query = query.Where(c => c.CreatedByUserId == filter.CreatedBy);

                if (filter.FromDate.HasValue)
                    query = query.Where(c => c.CreatedAt >= filter.FromDate.Value);

                if (filter.ToDate.HasValue)
                    query = query.Where(c => c.CreatedAt <= filter.ToDate.Value);

                if (!string.IsNullOrEmpty(filter.SearchTerm))
                {
                    query = query.Where(c => 
                        c.Title.Contains(filter.SearchTerm) ||
                        c.Description.Contains(filter.SearchTerm) ||
                        c.ClaimNumber.Contains(filter.SearchTerm));
                }

                // Apply ownership restriction
                if (!canViewAll)
                {
                    query = query.Where(c => c.CreatedByUserId == currentUserId);
                }

                // Apply sorting
                query = filter.SortBy?.ToLower() switch
                {
                    "createdat" => filter.SortDirection == "desc" 
                        ? query.OrderByDescending(c => c.CreatedAt)
                        : query.OrderBy(c => c.CreatedAt),
                    "title" => filter.SortDirection == "desc" 
                        ? query.OrderByDescending(c => c.Title)
                        : query.OrderBy(c => c.Title),
                    "status" => filter.SortDirection == "desc" 
                        ? query.OrderByDescending(c => c.Status)
                        : query.OrderBy(c => c.Status),
                    "priority" => filter.SortDirection == "desc" 
                        ? query.OrderByDescending(c => c.Priority)
                        : query.OrderBy(c => c.Priority),
                    _ => query.OrderByDescending(c => c.CreatedAt)
                };

                // Get total count
                var totalCount = await query.CountAsync();

                // Apply pagination
                var claims = await query
                    .Skip((filter.Page - 1) * filter.PageSize)
                    .Take(filter.PageSize)
                    .Select(c => new ClaimDto
                    {
                        Id = c.Id,
                        ClaimNumber = c.ClaimNumber,
                        Title = c.Title,
                        Description = c.Description,
                        Status = c.Status.ToString(),
                        Priority = c.Priority.ToString(),
                        Type = c.Type.ToString(),
                        Amount = c.Amount,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        CreatedBy = c.CreatedByUser.Name,
                        CreatedByEmail = c.CreatedByUser.Email,
                        AssignedTo = c.AssignedToUser != null ? c.AssignedToUser.Name : null,
                        AssignedToEmail = c.AssignedToUser != null ? c.AssignedToUser.Email : null,
                        DocumentCount = c.Documents.Count,
                        CommentCount = c.Comments.Count
                    })
                    .ToListAsync();

                var result = new PagedResult<ClaimDto>
                {
                    Items = claims,
                    TotalCount = totalCount,
                    Page = filter.Page,
                    PageSize = filter.PageSize,
                    TotalPages = (int)Math.Ceiling((double)totalCount / filter.PageSize)
                };

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving claims");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("my-claims")]
        [Authorize(Policy = "claims.view")]
        public async Task<ActionResult<IEnumerable<ClaimDto>>> GetMyClaims()
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var claims = await _context.Claims
                    .Include(c => c.CreatedByUser)
                    .Include(c => c.AssignedToUser)
                    .Where(c => c.CreatedByUserId == currentUserId)
                    .OrderByDescending(c => c.CreatedAt)
                    .Select(c => new ClaimDto
                    {
                        Id = c.Id,
                        ClaimNumber = c.ClaimNumber,
                        Title = c.Title,
                        Description = c.Description,
                        Status = c.Status.ToString(),
                        Priority = c.Priority.ToString(),
                        Type = c.Type.ToString(),
                        Amount = c.Amount,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        CreatedBy = c.CreatedByUser != null ? c.CreatedByUser.Name : "",
                        CreatedByEmail = c.CreatedByUser != null ? c.CreatedByUser.Email : "",
                        AssignedTo = c.AssignedToUser != null ? c.AssignedToUser.Name : null,
                        AssignedToEmail = c.AssignedToUser != null ? c.AssignedToUser.Email : null,
                        DocumentCount = c.Documents.Count,
                        CommentCount = c.Comments.Count
                    })
                    .ToListAsync();

                return Ok(claims);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving user's claims");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}")]
        [Authorize(Policy = "claims.view")]
        public async Task<ActionResult<ClaimDetailDto>> GetClaim(int id)
        {
            try
            {
                var claim = await _context.Claims
                    .Include(c => c.CreatedByUser)
                    .Include(c => c.AssignedToUser)
                    .Include(c => c.Documents)
                    .Include(c => c.Comments)
                        .ThenInclude(cc => cc.CreatedBy)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (claim == null)
                    return NotFound();

                // Determine if requester is privileged (adjuster/admin)
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                var privileged = false;
                if (!string.IsNullOrEmpty(currentUserId))
                {
                    privileged = await _authService.ValidateUserPermissionAsync(currentUserId, "claims.assign")
                                 || await _authService.ValidateUserPermissionAsync(currentUserId, "claims.approve")
                                 || await _authService.ValidateUserPermissionAsync(currentUserId, "rbac.users.view");
                }

                var claimDto = new ClaimDetailDto
                {
                    Id = claim.Id,
                    ClaimNumber = claim.ClaimNumber,
                    Title = claim.Title,
                    Description = claim.Description,
                    Status = claim.Status == ClaimStatus.Submitted ? "New" : claim.Status.ToString(),
                    Priority = claim.Priority.ToString(),
                    Type = claim.Type.ToString(),
                    Amount = claim.Amount,
                    CreatedAt = claim.CreatedAt,
                    UpdatedAt = claim.UpdatedAt,
                    CreatedBy = claim.CreatedByUser.Name,
                    CreatedByEmail = claim.CreatedByUser.Email,
                    AssignedTo = claim.AssignedToUser?.Name,
                    AssignedToEmail = claim.AssignedToUser?.Email,
                    Documents = claim.Documents.Select(d => new ClaimDocumentDto
                    {
                        Id = d.Id,
                        FileName = d.FileName,
                        FilePath = d.FilePath,
                        FileSize = d.FileSize,
                        ContentType = d.ContentType,
                        UploadedAt = d.UploadedAt
                    }).ToList(),
                    Comments = claim.Comments
                        .Where(c => privileged || !c.IsInternal)
                        .Select(c => new ClaimCommentDto
                    {
                        Id = c.Id,
                        Comment = c.Comment,
                        CreatedAt = c.CreatedAt,
                        UserName = c.CreatedBy.Name,
                        UserEmail = c.CreatedBy.Email,
                        IsInternal = c.IsInternal
                    })
                    .OrderByDescending(c => c.CreatedAt)
                    .ToList()
                };

                return Ok(claimDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving claim {ClaimId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost]
        [Authorize(Policy = "claims.create")]
        public async Task<ActionResult<ClaimDto>> CreateClaim([FromBody] CreateClaimDto createClaimDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                // Validate enum values
                if (!Enum.TryParse<ClaimType>(createClaimDto.Type, out var claimType))
                    return BadRequest("Invalid claim type");

                if (!Enum.TryParse<ClaimPriority>(createClaimDto.Priority, out var priority))
                    return BadRequest("Invalid priority");

                // Generate claim number
                var claimNumber = await GenerateClaimNumber();

                var claim = new Models.Claim
                {
                    ClaimNumber = claimNumber,
                    Title = createClaimDto.Title,
                    Description = createClaimDto.Description,
                    Type = claimType,
                    Priority = priority,
                    Amount = createClaimDto.Amount,
                    Status = ClaimStatus.Draft,
                    CreatedByUserId = currentUserId,
                    CreatedAt = DateTime.UtcNow,
                    UpdatedAt = DateTime.UtcNow
                };

                _context.Claims.Add(claim);
                await _context.SaveChangesAsync();

                // Log audit
                await _authService.LogAuditAsync(currentUserId, AuditAction.Create, 
                    $"Created claim {claim.ClaimNumber}");

                // Send notification if assigned
                if (!string.IsNullOrEmpty(createClaimDto.AssignedTo))
                {
                    var assignedUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == createClaimDto.AssignedTo);
                    if (assignedUser != null)
                    {
                        claim.AssignedToUserId = createClaimDto.AssignedTo;
                        claim.UpdatedAt = DateTime.UtcNow;
                        await _context.SaveChangesAsync();

                        await _notificationService.SendEmailAsync(
                            assignedUser.Email,
                            "New Claim Assignment",
                            $"You have been assigned a new claim: {claim.Title}",
                            assignedUser.Id, claim.Id, "claims");
                    }
                }

                var claimDto = new ClaimDto
                {
                    Id = claim.Id,
                    ClaimNumber = claim.ClaimNumber,
                    Title = claim.Title,
                    Description = claim.Description,
                    Status = claim.Status.ToString(),
                    Priority = claim.Priority.ToString(),
                    Type = claim.Type.ToString(),
                    Amount = claim.Amount,
                    CreatedAt = claim.CreatedAt,
                    UpdatedAt = claim.UpdatedAt,
                    CreatedBy = User.FindFirst(ClaimTypes.Name)?.Value ?? "Unknown",
                    CreatedByEmail = User.FindFirst(ClaimTypes.Email)?.Value ?? "Unknown"
                };

                return CreatedAtAction(nameof(GetClaim), new { id = claim.Id }, claimDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating claim");
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPut("{id}")]
        [Authorize(Policy = "claims.edit")]
        public async Task<ActionResult<ClaimDto>> UpdateClaim(int id, [FromBody] UpdateClaimDto updateClaimDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var claim = await _context.Claims
                    .Include(c => c.CreatedByUser)
                    .Include(c => c.AssignedToUser)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (claim == null)
                    return NotFound();

                var oldAssignedUserId = claim.AssignedToUserId;
                var changes = new List<string>();

                // Customers can only edit pre-submit (Draft) and only if owner
                if (claim.Status != ClaimStatus.Draft && claim.CreatedByUserId == currentUserId)
                {
                    return Forbid();
                }

                // Update fields
                if (!string.IsNullOrEmpty(updateClaimDto.Title) && claim.Title != updateClaimDto.Title)
                {
                    changes.Add($"Title: {claim.Title} â†’ {updateClaimDto.Title}");
                    claim.Title = updateClaimDto.Title;
                }

                if (!string.IsNullOrEmpty(updateClaimDto.Description) && claim.Description != updateClaimDto.Description)
                {
                    changes.Add($"Description updated");
                    claim.Description = updateClaimDto.Description;
                }

                if (Enum.TryParse<ClaimPriority>(updateClaimDto.Priority, out var priority) && claim.Priority != priority)
                {
                    changes.Add($"Priority: {claim.Priority} â†’ {priority}");
                    claim.Priority = priority;
                }

                if (updateClaimDto.Amount.HasValue && claim.Amount != updateClaimDto.Amount.Value)
                {
                    changes.Add($"Amount: {claim.Amount:C} â†’ {updateClaimDto.Amount.Value:C}");
                    claim.Amount = updateClaimDto.Amount.Value;
                }

                if (!string.IsNullOrEmpty(updateClaimDto.AssignedTo) && claim.AssignedToUserId != updateClaimDto.AssignedTo)
                {
                    var newAssignedUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == updateClaimDto.AssignedTo);
                    if (newAssignedUser != null)
                    {
                        changes.Add($"Assigned to: {claim.AssignedToUser?.Name ?? "Unassigned"} â†’ {newAssignedUser.Name}");
                        claim.AssignedToUserId = updateClaimDto.AssignedTo;
                    }
                }

                if (changes.Any())
                {
                    claim.UpdatedAt = DateTime.UtcNow;
                    await _context.SaveChangesAsync();

                    // Log audit
                    await _authService.LogAuditAsync(currentUserId, AuditAction.Update, 
                        $"Updated claim {claim.ClaimNumber}: {string.Join(", ", changes)}");

                    // Send notification for assignment changes
                    if (oldAssignedUserId != claim.AssignedToUserId && !string.IsNullOrEmpty(claim.AssignedToUserId))
                    {
                        var assignedUser = await _context.Users.FirstOrDefaultAsync(u => u.Id == claim.AssignedToUserId);
                        if (assignedUser != null)
                        {
                            await _notificationService.SendEmailAsync(
                                assignedUser.Email,
                                "Claim Assignment Updated",
                                $"You have been assigned to claim: {claim.Title}",
                                assignedUser.Id, claim.Id, "claims");
                        }
                    }
                }

                var claimDto = new ClaimDto
                {
                    Id = claim.Id,
                    ClaimNumber = claim.ClaimNumber,
                    Title = claim.Title,
                    Description = claim.Description,
                    Status = claim.Status.ToString(),
                    Priority = claim.Priority.ToString(),
                    Type = claim.Type.ToString(),
                    Amount = claim.Amount,
                    CreatedAt = claim.CreatedAt,
                    UpdatedAt = claim.UpdatedAt,
                    CreatedBy = claim.CreatedByUser.Name,
                    CreatedByEmail = claim.CreatedByUser.Email,
                    AssignedTo = claim.AssignedToUser?.Name,
                    AssignedToEmail = claim.AssignedToUser?.Email
                };

                return Ok(claimDto);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating claim {ClaimId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPatch("{id}/status")]
        [Authorize(Policy = "claims.edit")]
        public async Task<ActionResult> UpdateClaimStatus(int id, [FromBody] UpdateClaimStatusDto statusDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var statusStr = statusDto.Status;
                if (string.Equals(statusStr, "new", StringComparison.OrdinalIgnoreCase)) statusStr = ClaimStatus.Submitted.ToString();
                if (string.Equals(statusStr, "inreview", StringComparison.OrdinalIgnoreCase) || string.Equals(statusStr, "in review", StringComparison.OrdinalIgnoreCase)) statusStr = ClaimStatus.UnderReview.ToString();
                if (string.Equals(statusStr, "inforequested", StringComparison.OrdinalIgnoreCase) || string.Equals(statusStr, "info requested", StringComparison.OrdinalIgnoreCase)) statusStr = ClaimStatus.InfoRequested.ToString();

                if (!Enum.TryParse<ClaimStatus>(statusStr, out var newStatus))
                    return BadRequest("Invalid status");

                var claim = await _context.Claims
                    .Include(c => c.AssignedToUser)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (claim == null)
                    return NotFound();

                var oldStatus = claim.Status;

                bool allowed = oldStatus switch
                {
                    ClaimStatus.Draft => false,
                    ClaimStatus.Submitted => new[] { ClaimStatus.UnderReview, ClaimStatus.InfoRequested, ClaimStatus.Rejected }.Contains(newStatus),
                    ClaimStatus.UnderReview => new[] { ClaimStatus.Approved, ClaimStatus.Rejected, ClaimStatus.InfoRequested }.Contains(newStatus),
                    ClaimStatus.InfoRequested => new[] { ClaimStatus.UnderReview, ClaimStatus.Rejected }.Contains(newStatus),
                    ClaimStatus.Approved => new[] { ClaimStatus.Closed }.Contains(newStatus),
                    ClaimStatus.Rejected => new[] { ClaimStatus.Closed }.Contains(newStatus),
                    _ => false
                };

                if (!allowed)
                    return BadRequest("Status transition not allowed");

                if ((newStatus == ClaimStatus.Approved || newStatus == ClaimStatus.Rejected) &&
                    !await _authService.ValidateUserPermissionAsync(currentUserId, "claims.approve"))
                {
                    return Forbid();
                }

                claim.Status = newStatus;
                claim.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Log audit
                await _authService.LogAuditAsync(currentUserId, AuditAction.Update,
                    $"Updated claim {claim.ClaimNumber} status: {oldStatus} -> {newStatus}");

                // Add status history
                _context.ClaimStatusHistories.Add(new ClaimStatusHistory
                {
                    ClaimId = claim.Id,
                    FromStatus = oldStatus,
                    ToStatus = newStatus,
                    ReasonCode = statusDto.ReasonCode,
                    Comment = statusDto.Comment,
                    IsInternal = statusDto.IsInternal ?? true,
                    ChangedByUserId = currentUserId,
                    ChangedAt = DateTime.UtcNow
                });

                await _context.SaveChangesAsync();

                // Send notification
                if (claim.AssignedToUser != null)
                {
                    await _notificationService.SendEmailAsync(
                        claim.AssignedToUser.Email,
                        "Claim Status Updated",
                        $"Claim {claim.ClaimNumber} status has been updated to {newStatus}",
                        claim.AssignedToUserId, claim.Id, "claims");
                }

                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating claim status {ClaimId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("{id}/comments")]
        public async Task<ActionResult<ClaimCommentDto>> AddComment(int id, [FromBody] AddClaimCommentDto commentDto)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var claim = await _context.Claims
                    .Include(c => c.AssignedToUser)
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (claim == null)
                    return NotFound();

                // Only adjusters/admins can add internal comments
                var canInternal = await _authService.ValidateUserPermissionAsync(currentUserId, "claims.edit")
                                 || await _authService.ValidateUserPermissionAsync(currentUserId, "rbac.users.view");

                var comment = new ClaimComment
                {
                    ClaimId = id,
                    CreatedByUserId = currentUserId,
                    Comment = commentDto.Comment,
                    CreatedAt = DateTime.UtcNow,
                    IsInternal = canInternal && commentDto.IsInternal
                };

                _context.ClaimComments.Add(comment);
                await _context.SaveChangesAsync();

                // Update claim timestamp
                claim.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Get user details for response
                var user = await _context.Users.FirstOrDefaultAsync(u => u.Id == currentUserId);

                // Log audit
                await _authService.LogAuditAsync(currentUserId, AuditAction.Create, 
                    $"Added comment to claim {claim.ClaimNumber}");

                // Send notification to assigned user if different from commenter
                if (claim.AssignedToUser != null && claim.AssignedToUserId != currentUserId)
                {
                    await _notificationService.SendEmailAsync(
                        claim.AssignedToUser.Email,
                        "New Comment on Claim",
                        $"A new comment has been added to claim {claim.ClaimNumber}",
                        claim.AssignedToUserId, claim.Id, "claims");
                }

                var result = new ClaimCommentDto
                {
                    Id = comment.Id,
                    Comment = comment.Comment,
                    CreatedAt = comment.CreatedAt,
                    UserName = user?.Name ?? "Unknown",
                    UserEmail = user?.Email ?? "Unknown",
                    IsInternal = comment.IsInternal
                };

                return CreatedAtAction(nameof(GetClaim), new { id = claim.Id }, result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error adding comment to claim {ClaimId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpPost("{id}/submit")]
        [Authorize(Policy = "claims.create")]
        public async Task<ActionResult> SubmitClaim(int id)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var claim = await _context.Claims.FirstOrDefaultAsync(c => c.Id == id);
                if (claim == null)
                    return NotFound();

                if (claim.CreatedByUserId != currentUserId)
                    return Forbid();

                if (claim.Status != ClaimStatus.Draft)
                    return BadRequest("Only draft claims can be submitted");

                var old = claim.Status;
                claim.Status = ClaimStatus.Submitted;
                claim.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                _context.ClaimStatusHistories.Add(new ClaimStatusHistory
                {
                    ClaimId = claim.Id,
                    FromStatus = old,
                    ToStatus = claim.Status,
                    ReasonCode = "Submitted",
                    Comment = null,
                    IsInternal = false,
                    ChangedByUserId = currentUserId,
                    ChangedAt = DateTime.UtcNow
                });
                await _context.SaveChangesAsync();

                await _authService.LogAuditAsync(currentUserId, AuditAction.Update, $"Submitted claim {claim.ClaimNumber}");
                return Ok();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error submitting claim {ClaimId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("{id}/history")]
        [Authorize(Policy = "claims.view")]
        public async Task<ActionResult<IEnumerable<ClaimHistoryItemDto>>> GetHistory(int id)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var claim = await _context.Claims.Include(c => c.CreatedByUser).FirstOrDefaultAsync(c => c.Id == id);
                if (claim == null)
                    return NotFound();

                var privileged = await _authService.ValidateUserPermissionAsync(currentUserId, "claims.assign")
                                  || await _authService.ValidateUserPermissionAsync(currentUserId, "claims.approve")
                                  || await _authService.ValidateUserPermissionAsync(currentUserId, "rbac.users.view");

                var comments = await _context.ClaimComments
                    .Where(c => c.ClaimId == id && (privileged || !c.IsInternal))
                    .Include(c => c.CreatedBy)
                    .Select(c => new ClaimHistoryItemDto
                    {
                        Type = "comment",
                        At = c.CreatedAt,
                        UserName = c.CreatedBy.Name,
                        UserEmail = c.CreatedBy.Email,
                        Comment = c.Comment,
                        IsInternal = c.IsInternal
                    }).ToListAsync();

                var statuses = await _context.ClaimStatusHistories
                    .Where(h => h.ClaimId == id && (privileged || !h.IsInternal))
                    .Include(h => h.ChangedBy)
                    .Select(h => new ClaimHistoryItemDto
                    {
                        Type = "status",
                        At = h.ChangedAt,
                        UserName = h.ChangedBy.Name,
                        UserEmail = h.ChangedBy.Email,
                        FromStatus = h.FromStatus == ClaimStatus.Submitted ? "New" : h.FromStatus.ToString(),
                        ToStatus = h.ToStatus == ClaimStatus.Submitted ? "New" : h.ToStatus.ToString(),
                        ReasonCode = h.ReasonCode,
                        Comment = h.Comment,
                        IsInternal = h.IsInternal
                    }).ToListAsync();

                var items = comments.Concat(statuses).OrderByDescending(i => i.At).ToList();
                return Ok(items);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting history for claim {ClaimId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpDelete("{id}")]
        [Authorize(Policy = "claims.delete")]
        public async Task<ActionResult> DeleteClaim(int id)
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var claim = await _context.Claims.FirstOrDefaultAsync(c => c.Id == id);
                if (claim == null)
                    return NotFound();

                // Soft delete
                claim.IsDeleted = true;
                claim.UpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();

                // Log audit
                await _authService.LogAuditAsync(currentUserId, AuditAction.Delete, 
                    $"Deleted claim {claim.ClaimNumber}");

                return NoContent();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting claim {ClaimId}", id);
                return StatusCode(500, "Internal server error");
            }
        }

        [HttpGet("dashboard")]
        [Authorize(Policy = "claims.view")]
        public async Task<ActionResult<ClaimDashboardDto>> GetDashboard()
        {
            try
            {
                var currentUserId = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
                if (string.IsNullOrEmpty(currentUserId))
                    return Unauthorized();

                var totalClaims = await _context.Claims.Where(c => !c.IsDeleted).CountAsync();
                var pendingClaims = await _context.Claims.Where(c => !c.IsDeleted && c.Status == ClaimStatus.Pending).CountAsync();
                var approvedClaims = await _context.Claims.Where(c => !c.IsDeleted && c.Status == ClaimStatus.Approved).CountAsync();
                var rejectedClaims = await _context.Claims.Where(c => !c.IsDeleted && c.Status == ClaimStatus.Rejected).CountAsync();
                var myAssignedClaims = await _context.Claims.Where(c => !c.IsDeleted && c.AssignedToUserId == currentUserId).CountAsync();

                var recentClaims = await _context.Claims
                    .Where(c => !c.IsDeleted)
                    .Include(c => c.CreatedByUser)
                    .Include(c => c.AssignedToUser)
                    .OrderByDescending(c => c.CreatedAt)
                    .Take(5)
                    .Select(c => new ClaimDto
                    {
                        Id = c.Id,
                        ClaimNumber = c.ClaimNumber,
                        Title = c.Title,
                        Status = c.Status.ToString(),
                        Priority = c.Priority.ToString(),
                        Type = c.Type.ToString(),
                        Amount = c.Amount,
                        CreatedAt = c.CreatedAt,
                        CreatedBy = c.CreatedByUser.Name,
                        AssignedTo = c.AssignedToUser != null ? c.AssignedToUser.Name : null
                    })
                    .ToListAsync();

                var dashboard = new ClaimDashboardDto
                {
                    TotalClaims = totalClaims,
                    PendingClaims = pendingClaims,
                    ApprovedClaims = approvedClaims,
                    RejectedClaims = rejectedClaims,
                    MyAssignedClaims = myAssignedClaims,
                    RecentClaims = recentClaims
                };

                return Ok(dashboard);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving dashboard data");
                return StatusCode(500, "Internal server error");
            }
        }

        private async Task<string> GenerateClaimNumber()
        {
            var today = DateTime.Today;
            var prefix = $"CLM{today:yyyyMMdd}";
            
            var lastClaim = await _context.Claims
                .Where(c => c.ClaimNumber.StartsWith(prefix))
                .OrderByDescending(c => c.ClaimNumber)
                .FirstOrDefaultAsync();

            var sequence = 1;
            if (lastClaim != null)
            {
                var lastSequence = lastClaim.ClaimNumber.Substring(prefix.Length);
                if (int.TryParse(lastSequence, out var num))
                    sequence = num + 1;
            }

            return $"{prefix}{sequence:D4}";
        }
    }
}

