using TechCorp.ProjectManager.Domain.Enums;

namespace TechCorp.ProjectManager.Domain.Entities;

public class User : BaseEntity
{
    public required string Email { get; set; }
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
    public string? PhoneNumber { get; set; }
    public string? Department { get; set; }
    public string? JobTitle { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime? LastLoginDate { get; set; }
    public string? ProfileImageUrl { get; set; }
    public UserStatus Status { get; set; } = UserStatus.Active;
    
    // Azure AD properties
    public string? AzureAdId { get; set; }
    public string? AzureAdTenantId { get; set; }
    
    // Navigation properties
    public ICollection<UserRole> UserRoles { get; set; } = new List<UserRole>();
    public ICollection<Project> ManagedProjects { get; set; } = new List<Project>();
    public ICollection<Project> AssignedProjects { get; set; } = new List<Project>();
    public ICollection<Project> CreatedProjects { get; set; } = new List<Project>();
    public ICollection<Project> ProjectMemberships { get; set; } = new List<Project>();
    public ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
    public ICollection<TaskComment> TaskComments { get; set; } = new List<TaskComment>();
    public ICollection<AuditLog> AuditLogs { get; set; } = new List<AuditLog>();
    public ICollection<Notification> Notifications { get; set; } = new List<Notification>();
}
