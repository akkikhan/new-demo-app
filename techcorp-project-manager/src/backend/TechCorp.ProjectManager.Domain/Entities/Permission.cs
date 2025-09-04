using TechCorp.ProjectManager.Domain.Enums;

namespace TechCorp.ProjectManager.Domain.Entities;

public class Permission : BaseEntity
{
    public required string Name { get; set; }
    public string? Description { get; set; }
    public PermissionAction Action { get; set; }
    public PermissionResource Resource { get; set; }
    public bool IsSystemPermission { get; set; } = false;
    public string? Category { get; set; }
    
    // Navigation properties
    public ICollection<RolePermission> RolePermissions { get; set; } = new List<RolePermission>();
}
