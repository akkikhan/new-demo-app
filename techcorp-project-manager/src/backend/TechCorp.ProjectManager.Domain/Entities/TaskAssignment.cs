namespace TechCorp.ProjectManager.Domain.Entities;

public class TaskAssignment : BaseEntity
{
    // Foreign keys  
    public Guid TaskId { get; set; }
    public Guid AssignedToUserId { get; set; }
    public Guid AssignedByUserId { get; set; }
    
    // Alias for backward compatibility
    public Guid UserId => AssignedToUserId;
    
    public DateTime AssignedDate { get; set; } = DateTime.UtcNow;
    public DateTime? DueDate { get; set; }
    public string? Notes { get; set; }
    public bool IsActive { get; set; } = true;
    public int EstimatedHours { get; set; }
    public int ActualHours { get; set; }
    
    // Navigation properties
    public ProjectTask Task { get; set; } = null!;
    public User AssignedTo { get; set; } = null!;
    public User AssignedBy { get; set; } = null!;
    
    // Alias for backward compatibility  
    public User User => AssignedTo;
}
