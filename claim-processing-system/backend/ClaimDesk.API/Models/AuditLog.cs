using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public enum AuditAction
    {
        Create = 1,
        Update = 2,
        Delete = 3,
        Login = 4,
        Logout = 5,
        View = 6,
        Export = 7,
        Import = 8,
        Approve = 9,
        Reject = 10
    }

    public class AuditLog
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string TableName { get; set; } = string.Empty;
        
        public int? RecordId { get; set; }
        
        public AuditAction Action { get; set; }
        
        [StringLength(50)]
        public string? Module { get; set; } // auth, rbac, logging, notifications
        
        [StringLength(2000)]
        public string? Details { get; set; }
        
        public string? OldValues { get; set; } // JSON
        
        public string? NewValues { get; set; } // JSON
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        [StringLength(45)]
        public string? IpAddress { get; set; }
        
        [StringLength(500)]
        public string? UserAgent { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public virtual User User { get; set; } = null!;
    }
}
