namespace TechCorp.ProjectManager.Domain.Enums
{
    public enum SystemRole
    {
        SuperAdmin = 1,
        ProjectManager = 2,
        TeamLead = 3,
        Developer = 4,
        Client = 5
    }

    public enum PermissionAction
    {
        Create,
        Read,
        Update,
        Delete,
        Assign,
        Configure,
        All
    }

    public enum PermissionResource
    {
        Users,
        Projects,
        Tasks,
        Teams,
        Reports,
        Audit,
        System,
        Documents
    }

    public enum ProjectStatus
    {
        Planning,
        Active,
        OnHold,
        Completed,
        Cancelled
    }

    public enum TaskStatus
    {
        ToDo,
        InProgress,
        InReview,
        Testing,
        Completed,
        Blocked,
        Cancelled
    }

    public enum Priority
    {
        Low = 1,
        Medium = 2,
        High = 3,
        Critical = 4
    }

    public enum UserStatus
    {
        Active,
        Inactive,
        Suspended,
        PendingApproval
    }

    public enum NotificationType
    {
        TaskAssigned,
        TaskCompleted,
        ProjectUpdated,
        Comment,
        SystemMessage
    }

    public enum DocumentType
    {
        ProjectDocument,
        TaskAttachment,
        UserAvatar,
        Report
    }
}
