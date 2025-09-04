using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public class ClaimDocument
    {
        public int Id { get; set; }
        
        public int ClaimId { get; set; }
        public virtual Claim Claim { get; set; } = null!;
        
        [Required]
        [StringLength(255)]
        public string FileName { get; set; } = string.Empty;
        
        [Required]
        [StringLength(500)]
        public string FilePath { get; set; } = string.Empty;
        
        [StringLength(100)]
        public string? ContentType { get; set; }
        
        public long FileSize { get; set; }
        
        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
        
        public string UploadedByUserId { get; set; } = string.Empty;
        public virtual User UploadedBy { get; set; } = null!;
    }
}
