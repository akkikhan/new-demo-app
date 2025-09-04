using System.ComponentModel.DataAnnotations;

namespace TechCorp.ProjectManager.Domain.Entities
{
    public class ProjectTask : BaseEntity
    {
        [Required]
        [MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(2000)]
        public string? Description { get; set; }

        [Required]
        [MaxLength(50)]
        public string Status { get; set; } = TaskStatus.ToDo;

        [Required]
        [MaxLength(20)]
        public string Priority { get; set; } = TaskPriority.Medium;

        public DateTime? StartDate { get; set; }

        public DateTime? DueDate { get; set; }

        public DateTime? CompletedDate { get; set; }

        public int EstimatedHours { get; set; } = 0;

        public int ActualHours { get; set; } = 0;

        [Range(0, 100)]
        public int ProgressPercentage { get; set; } = 0;

        [Required]
        public Guid ProjectId { get; set; }

        public Guid? AssignedTo { get; set; }

        public Guid? ParentTaskId { get; set; }

        [MaxLength(1000)]
        public string? Notes { get; set; }

        public bool IsArchived { get; set; } = false;

        // Navigation properties
        public virtual Project Project { get; set; } = null!;
        public virtual User? AssignedUser { get; set; }
        public virtual ProjectTask? ParentTask { get; set; }
        public virtual ICollection<ProjectTask> SubTasks { get; set; } = new List<ProjectTask>();
        public virtual ICollection<TaskAssignment> TaskAssignments { get; set; } = new List<TaskAssignment>();
        public virtual ICollection<TaskComment> TaskComments { get; set; } = new List<TaskComment>();
        public virtual ICollection<Document> Documents { get; set; } = new List<Document>();
    }

    public static class TaskStatus
    {
        public const string ToDo = "ToDo";
        public const string InProgress = "InProgress";
        public const string InReview = "InReview";
        public const string Testing = "Testing";
        public const string Done = "Done";
        public const string Blocked = "Blocked";
        public const string Cancelled = "Cancelled";

        public static readonly string[] AllStatuses = { ToDo, InProgress, InReview, Testing, Done, Blocked, Cancelled };
    }

    public static class TaskPriority
    {
        public const string Low = "Low";
        public const string Medium = "Medium";
        public const string High = "High";
        public const string Critical = "Critical";

        public static readonly string[] AllPriorities = { Low, Medium, High, Critical };
    }
}
