using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public class ClaimComment
    {
        public int Id { get; set; }
        
        public int ClaimId { get; set; }
        public virtual Claim Claim { get; set; } = null!;
        
        [Required]
        [StringLength(2000)]
        public string Comment { get; set; } = string.Empty;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        public string CreatedByUserId { get; set; } = string.Empty;
        public virtual User CreatedBy { get; set; } = null!;
        
        public bool IsInternal { get; set; } = false; // Internal comments not visible to claim submitter
    }
}
