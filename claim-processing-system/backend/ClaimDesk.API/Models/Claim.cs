using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public enum ClaimStatus
    {
        Draft = 0,
        Submitted = 1, // Treated as "New" in UI
        UnderReview = 2,
        Pending = 3,
        InfoRequested = 7,
        Approved = 4,
        Rejected = 5,
        Closed = 6
    }

    public enum ClaimPriority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum ClaimType
    {
        Medical = 1,
        Dental = 2,
        Vision = 3,
        Prescription = 4,
        Other = 5
    }

    public class Claim
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string ClaimNumber { get; set; } = string.Empty;
        
        [Required]
        [StringLength(255)]
        public string Title { get; set; } = string.Empty;
        
        [StringLength(2000)]
        public string? Description { get; set; }
        
        public ClaimStatus Status { get; set; } = ClaimStatus.Draft;
        
        public ClaimPriority Priority { get; set; } = ClaimPriority.Medium;

        public ClaimType Type { get; set; } = ClaimType.Other;
        
        [Range(0, double.MaxValue)]
        public decimal Amount { get; set; }
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? ReviewedAt { get; set; }
        
        public DateTime? ClosedAt { get; set; }

        public bool IsDeleted { get; set; } = false;
        
        // Foreign Keys
        public string CreatedByUserId { get; set; } = string.Empty;
        public virtual User CreatedByUser { get; set; } = null!;
        
        public string? AssignedToUserId { get; set; }
        public virtual User? AssignedToUser { get; set; }
        
        // Navigation properties
        public virtual ICollection<ClaimDocument> Documents { get; set; } = new List<ClaimDocument>();
        public virtual ICollection<ClaimComment> Comments { get; set; } = new List<ClaimComment>();
    }
}
