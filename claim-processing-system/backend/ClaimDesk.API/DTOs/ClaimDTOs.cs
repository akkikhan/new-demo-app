using System.ComponentModel.DataAnnotations;
using ClaimDesk.API.Models;

namespace ClaimDesk.API.DTOs
{
    public class ClaimDto
    {
        public int Id { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string CreatedByEmail { get; set; } = string.Empty;
        public string? AssignedTo { get; set; }
        public string? AssignedToEmail { get; set; }
        public int DocumentCount { get; set; }
        public int CommentCount { get; set; }
    }

    public class ClaimDetailDto
    {
        public int Id { get; set; }
        public string ClaimNumber { get; set; } = string.Empty;
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public string CreatedBy { get; set; } = string.Empty;
        public string CreatedByEmail { get; set; } = string.Empty;
        public string? AssignedTo { get; set; }
        public string? AssignedToEmail { get; set; }
        public List<ClaimDocumentDto> Documents { get; set; } = new();
        public List<ClaimCommentDto> Comments { get; set; } = new();
    }

    public class CreateClaimDto
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        [Required]
        public string Type { get; set; } = string.Empty;
        
        [Required]
        public string Priority { get; set; } = string.Empty;
        
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }
        
        public string? AssignedTo { get; set; }
    }

    public class UpdateClaimDto
    {
        [StringLength(255)]
        public string? Title { get; set; }
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        public string? Priority { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal? Amount { get; set; }
        
        public string? AssignedTo { get; set; }
    }

    public class UpdateClaimStatusDto
    {
        [Required]
        public string Status { get; set; } = string.Empty;
        public string? ReasonCode { get; set; }
        public string? Comment { get; set; }
        public bool? IsInternal { get; set; }
    }

    public class AddClaimCommentDto
    {
        [Required]
        [StringLength(2000)]
        public string Comment { get; set; } = string.Empty;
        public bool IsInternal { get; set; } = false;
    }

    public class ClaimFilterDto
    {
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public string? Type { get; set; }
        public string? AssignedTo { get; set; }
        public string? CreatedBy { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? SearchTerm { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string? SortBy { get; set; } = "CreatedAt";
        public string SortDirection { get; set; } = "desc";
    }

    public class ClaimDashboardDto
    {
        public int TotalClaims { get; set; }
        public int PendingClaims { get; set; }
        public int ApprovedClaims { get; set; }
        public int RejectedClaims { get; set; }
        public int MyAssignedClaims { get; set; }
        public List<ClaimDto> RecentClaims { get; set; } = new();
    }

    public class CreateClaimRequest
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        public ClaimPriority Priority { get; set; } = ClaimPriority.Medium;
        
        [Range(0, double.MaxValue)]
        public decimal ClaimAmount { get; set; }
    }

    public class UpdateClaimRequest
    {
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        public ClaimStatus Status { get; set; }
        
        public ClaimPriority Priority { get; set; }
        
        [Range(0, double.MaxValue)]
        public decimal ClaimAmount { get; set; }
        
        public int? AssignedToUserId { get; set; }
    }

    public class ClaimDocumentDto
    {
        public int Id { get; set; }
        public string FileName { get; set; } = string.Empty;
        public string FilePath { get; set; } = string.Empty;
        public string? ContentType { get; set; }
        public long FileSize { get; set; }
        public DateTime UploadedAt { get; set; }
        public UserDto UploadedBy { get; set; } = null!;
    }

    public class ClaimCommentDto
    {
        public int Id { get; set; }
        public string Comment { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;
        public bool IsInternal { get; set; }
    }

    public class ClaimHistoryItemDto
    {
        public string Type { get; set; } = string.Empty; // "status" or "comment"
        public DateTime At { get; set; }
        public string UserName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        // for status change
        public string? FromStatus { get; set; }
        public string? ToStatus { get; set; }
        public string? ReasonCode { get; set; }
        public string? Comment { get; set; }
        public bool IsInternal { get; set; }
    }

    public class AddCommentRequest
    {
        [Required]
        [StringLength(2000)]
        public string Comment { get; set; } = string.Empty;
        
        public bool IsInternal { get; set; } = false;
    }

    public class ClaimFilterRequest
    {
        public ClaimStatus? Status { get; set; }
        public ClaimPriority? Priority { get; set; }
        public int? AssignedToUserId { get; set; }
        public int? CreatedByUserId { get; set; }
        public DateTime? SubmittedAfter { get; set; }
        public DateTime? SubmittedBefore { get; set; }
        public string? SearchTerm { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
        public string SortBy { get; set; } = "SubmittedAt";
        public bool SortDescending { get; set; } = true;
    }

    public class ClaimAssignRequest
    {
        [Required]
        public int AssignedToUserId { get; set; }
    }

    public class ClaimStatusUpdateRequest
    {
        [Required]
        public ClaimStatus Status { get; set; }
        
        public string? Comment { get; set; }
    }
}
