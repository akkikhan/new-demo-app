using System.ComponentModel.DataAnnotations;

namespace ClaimDesk.API.Models
{
    public class Permission
    {
        public int Id { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Name { get; set; } = string.Empty;
        
        [StringLength(255)]
        public string? Description { get; set; }
        
        [Required]
        [StringLength(50)]
        public string Module { get; set; } = string.Empty; // auth, rbac, logging, notifications
        
        [Required]
        [StringLength(50)]
        public string Action { get; set; } = string.Empty; // create, read, update, delete, assign, etc.
        
        public bool IsActive { get; set; } = true;
        
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        
        // Navigation properties
        public virtual ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
    }
}
