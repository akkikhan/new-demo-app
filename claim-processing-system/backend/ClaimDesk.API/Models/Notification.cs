using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public enum NotificationStatus
    {
        Pending = 1,
        Sent = 2,
        Failed = 3,
        Cancelled = 4
    }

    public enum NotificationType
    {
        Email = 1,
        SMS = 2,
        InApp = 3,
        Push = 4,
        ClaimAssignment = 5,
        ClaimStatusUpdate = 6,
        ClaimComment = 7,
        UserWelcome = 8,
        UserStatusUpdate = 9,
        RoleUpdate = 10
    }

    public class Notification
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(255)]
        public string Subject { get; set; } = string.Empty;
        
        [Required]
        public string Message { get; set; } = string.Empty;
        
        public NotificationType Type { get; set; } = NotificationType.Email;
        
        public NotificationStatus Status { get; set; } = NotificationStatus.Pending;
        
        [Required]
        [StringLength(255)]
        public string Recipient { get; set; } = string.Empty; // Email, phone number, etc.
        
        [StringLength(50)]
        public string? Module { get; set; } // auth, rbac, logging, notifications
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public DateTime? SentAt { get; set; }
        
        public int? RetryCount { get; set; } = 0;
        
        [StringLength(500)]
        public string? ErrorMessage { get; set; }
        
        public string? UserId { get; set; }
        public virtual User? User { get; set; }
        
        public int? ClaimId { get; set; }
        public virtual Claim? Claim { get; set; }
    }
}
