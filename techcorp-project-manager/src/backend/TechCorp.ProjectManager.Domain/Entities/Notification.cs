using TechCorp.ProjectManager.Domain.Enums;

namespace TechCorp.ProjectManager.Domain.Entities;

public class Notification : BaseEntity
{
    public required string Title { get; set; }
    public required string Message { get; set; }
    public NotificationType Type { get; set; }
    public bool IsRead { get; set; } = false;
    public DateTime? ReadAt { get; set; }
    public string? ActionUrl { get; set; }
    public string? Metadata { get; set; } // JSON for additional data
    
    // Foreign keys
    public Guid UserId { get; set; }
    public Guid? RelatedEntityId { get; set; }
    public string? RelatedEntityType { get; set; }
    
    // Navigation property
    public User User { get; set; } = null!;
}
