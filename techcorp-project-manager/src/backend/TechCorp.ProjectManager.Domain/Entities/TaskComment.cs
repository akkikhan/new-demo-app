namespace TechCorp.ProjectManager.Domain.Entities;

public class TaskComment : BaseEntity
{
    public required string Comment { get; set; }
    public bool IsInternal { get; set; } = false;
    public string? Attachments { get; set; } // JSON array of file paths
    
    // Foreign keys
    public Guid TaskId { get; set; }
    public Guid UserId { get; set; }
    public Guid? ParentCommentId { get; set; }
    
    // Navigation properties
    public ProjectTask Task { get; set; } = null!;
    public User User { get; set; } = null!;
    public TaskComment? ParentComment { get; set; }
    public ICollection<TaskComment> Replies { get; set; } = new List<TaskComment>();
}
