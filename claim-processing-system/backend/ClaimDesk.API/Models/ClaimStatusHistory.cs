using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public class ClaimStatusHistory
    {
        public int Id { get; set; }

        public int ClaimId { get; set; }
        public virtual Claim Claim { get; set; } = null!;

        [Required]
        public ClaimStatus FromStatus { get; set; }

        [Required]
        public ClaimStatus ToStatus { get; set; }

        [StringLength(100)]
        public string? ReasonCode { get; set; }

        [StringLength(2000)]
        public string? Comment { get; set; }

        public bool IsInternal { get; set; } = false;

        public string ChangedByUserId { get; set; } = string.Empty;
        public virtual User ChangedBy { get; set; } = null!;

        public DateTime ChangedAt { get; set; } = DateTime.UtcNow;
    }
}

