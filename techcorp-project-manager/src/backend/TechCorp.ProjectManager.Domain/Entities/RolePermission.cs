namespace TechCorp.ProjectManager.Domain.Entities;

public class RolePermission : BaseEntity
{
    // Foreign keys
    public Guid RoleId { get; set; }
    public Guid PermissionId { get; set; }
    
    public DateTime GrantedDate { get; set; } = DateTime.UtcNow;
    public string? GrantedBy { get; set; }
    public bool IsActive { get; set; } = true;
    
    // Navigation properties
    public Role Role { get; set; } = null!;
    public Permission Permission { get; set; } = null!;
}
