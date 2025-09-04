using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public class UserRole
    {
        public int Id { get; set; }
        
        public string UserId { get; set; } = string.Empty;
        public virtual User User { get; set; } = null!;
        
        public int RoleId { get; set; }
        public virtual Role Role { get; set; } = null!;
        
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;
    }
}
