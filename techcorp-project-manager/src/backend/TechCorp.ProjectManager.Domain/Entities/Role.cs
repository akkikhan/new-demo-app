namespace TechCorp.ProjectManager.Domain.Entities;

public class Role : BaseEntity
{
    public required string Name { get; set; }
    public string? NormalizedName { get; set; }
    public string? Description { get; set; }
    public bool IsSystemRole { get; set; } = false;
    public bool IsActive { get; set; } = true;
    public int Priority { get; set; } = 0; // Higher values have more priority
    
    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
