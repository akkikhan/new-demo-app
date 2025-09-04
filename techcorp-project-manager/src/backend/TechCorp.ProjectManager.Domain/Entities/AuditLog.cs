namespace TechCorp.ProjectManager.Domain.Entities;

public class AuditLog : BaseEntity
{
    public required string Action { get; set; }
    public required string TableName { get; set; }
    public Guid? RecordId { get; set; }
    public string? OldValues { get; set; }
    public string? NewValues { get; set; }
    public string? Changes { get; set; }
    public required string UserEmail { get; set; }
    public string? IpAddress { get; set; }
    public string? UserAgent { get; set; }
    
    // Additional properties for compatibility
    public string? EntityType { get; set; }
    public string? EntityId { get; set; }
    public string? Details { get; set; }
    public DateTime Timestamp { get; set; } = DateTime.UtcNow;
    public string? Severity { get; set; }
    
    // Foreign key
    public Guid UserId { get; set; }
    
    // Navigation property
    public User User { get; set; } = null!;
}
