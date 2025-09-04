namespace TechCorp.ProjectManager.Domain.Entities;

public class UserRole : BaseEntity
{
    // Foreign keys
    public Guid UserId { get; set; }
    public Guid RoleId { get; set; }
    
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    public DateTime? ExpiryDate { get; set; }
    public bool IsActive { get; set; } = true;
    public string? AssignedBy { get; set; }
    public string? Notes { get; set; }
    
    // Navigation properties
    public User User { get; set; } = null!;
    public Role Role { get; set; } = null!;
}
