using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace TechCorp.ProjectManager.Domain.Entities
{
    public class Project : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(1000)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = ProjectStatus.Planning; // Planning, Active, OnHold, Completed, Cancelled

        [Required]
        public DateTime StartDate { get; set; }

        public DateTime? EndDate { get; set; }

        public DateTime? ActualEndDate { get; set; }

        [Required]
        public Guid ProjectManagerId { get; set; }

        [Range(0, 100)]
        public decimal CompletionPercentage { get; set; } = 0;

        [Column(TypeName = "decimal(18,2)")]
        public decimal? Budget { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal? ActualCost { get; set; }

        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } = ProjectPriority.Medium; // Low, Medium, High, Critical

        [MaxLength(50)]
        public string? Color { get; set; } = "#007bff"; // For UI display

        public bool IsPublic { get; set; } = false;

        // Navigation properties
        public virtual User ProjectManager { get; set; } = null!;
        public virtual ICollection<ProjectMember> ProjectMembers { get; set; } = new List<ProjectMember>();
        public virtual ICollection<ProjectTask> Tasks { get; set; } = new List<ProjectTask>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }

    public class ProjectMember : BaseEntity
    {
        [Required]
        public Guid ProjectId { get; set; }

        [Required]
        public Guid UserId { get; set; }

        [Required]
        [MaxLength(50)]
        public string Role { get; set; } = ProjectMemberRole.Member; // Owner, Manager, Lead, Member, Viewer

        public DateTime JoinedAt { get; set; } = DateTime.UtcNow;

        public DateTime? LeftAt { get; set; }

        public bool IsActive { get; set; } = true;

        // Navigation properties
        public virtual Project Project { get; set; } = null!;
        public virtual User User { get; set; } = null!;
    }

    public static class ProjectStatus
    {
        public const string Planning = "Planning";
        public const string Active = "Active";
        public const string OnHold = "OnHold";
        public const string Completed = "Completed";
        public const string Cancelled = "Cancelled";

        public static readonly string[] AllStatuses = { Planning, Active, OnHold, Completed, Cancelled };
    }

    public static class ProjectPriority
    {
        public const string Low = "Low";
        public const string Medium = "Medium";
        public const string High = "High";
        public const string Critical = "Critical";

        public static readonly string[] AllPriorities = { Low, Medium, High, Critical };
    }

    public static class ProjectMemberRole
    {
        public const string Owner = "Owner";
        public const string Manager = "Manager";
        public const string Lead = "Lead";
        public const string Member = "Member";
        public const string Viewer = "Viewer";

        public static readonly string[] AllRoles = { Owner, Manager, Lead, Member, Viewer };
    }
}
