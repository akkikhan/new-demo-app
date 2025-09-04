using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public class RolePermission
    {
        public int Id { get; set; }
        
        public int RoleId { get; set; }
        public virtual Role Role { get; set; } = null!;
        
        public int PermissionId { get; set; }
        public virtual Permission Permission { get; set; } = null!;
        
        public DateTime AssignedAt { get; set; } = DateTime.UtcNow;
        
        public bool IsActive { get; set; } = true;
    }
}
