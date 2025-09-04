using TechCorp.ProjectManager.Domain.Enums;

namespace TechCorp.ProjectManager.Domain.Entities;

public class Document : BaseEntity
{
    public required string FileName { get; set; }
    public string? OriginalFileName { get; set; }
    public required string FilePath { get; set; }
    public required string FileExtension { get; set; }
    public long FileSize { get; set; }
    public string? ContentType { get; set; }
    public string? Description { get; set; }
    public DocumentType DocumentType { get; set; }
    public bool IsPublic { get; set; } = false;
    
    // Foreign keys
    public Guid? ProjectId { get; set; }
    public Guid? TaskId { get; set; }
    public Guid UploadedByUserId { get; set; }
    
    // Navigation properties
    public Project? Project { get; set; }
    public ProjectTask? Task { get; set; }
    public User UploadedBy { get; set; } = null!;
    
    // Alias for backward compatibility
    public User? UploadedByUser => UploadedBy;
}
