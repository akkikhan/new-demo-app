using System.Linq.Expressions;
using TechCorp.ProjectManager.Domain.Entities;

namespace TechCorp.ProjectManager.Domain.Interfaces
{
    public interface IRepository<T> where T : BaseEntity
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T?> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        Task<T> AddAsync(T entity);
        Task<IEnumerable<T>> AddRangeAsync(IEnumerable<T> entities);
        Task UpdateAsync(T entity);
        Task DeleteAsync(Guid id);
        Task DeleteAsync(T entity);
        Task<int> CountAsync();
        Task<int> CountAsync(Expression<Func<T, bool>> predicate);
        Task<bool> ExistsAsync(Expression<Func<T, bool>> predicate);
    }

    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByAzureAdObjectIdAsync(string azureAdObjectId);
        Task<IEnumerable<User>> GetUsersByRoleAsync(string roleName);
        Task<IEnumerable<User>> GetActiveUsersAsync();
        Task<IEnumerable<User>> GetProjectMembersAsync(Guid projectId);
        Task<bool> HasPermissionAsync(Guid userId, string permission);
        Task<IEnumerable<string>> GetUserPermissionsAsync(Guid userId);
        Task<IEnumerable<Role>> GetUserRolesAsync(Guid userId);
    }

    public interface IProjectRepository : IRepository<Project>
    {
        Task<IEnumerable<Project>> GetUserProjectsAsync(Guid userId);
        Task<IEnumerable<Project>> GetProjectsByStatusAsync(string status);
        Task<IEnumerable<Project>> GetProjectsByManagerAsync(Guid managerId);
        Task<Project?> GetProjectWithMembersAsync(Guid projectId);
        Task<Project?> GetProjectWithTasksAsync(Guid projectId);
        Task<bool> IsUserProjectMemberAsync(Guid userId, Guid projectId);
        Task<string?> GetUserRoleInProjectAsync(Guid userId, Guid projectId);
    }

    public interface ITaskRepository : IRepository<ProjectTask>
    {
        Task<IEnumerable<ProjectTask>> GetProjectTasksAsync(Guid projectId);
        Task<IEnumerable<ProjectTask>> GetUserTasksAsync(Guid userId);
        Task<IEnumerable<ProjectTask>> GetTasksByStatusAsync(string status);
        Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync();
        Task<ProjectTask?> GetTaskWithCommentsAsync(Guid taskId);
        Task<ProjectTask?> GetTaskWithAssignmentsAsync(Guid taskId);
        Task<IEnumerable<ProjectTask>> GetSubTasksAsync(Guid parentTaskId);
    }

    public interface IUnitOfWork : IDisposable
    {
        IUserRepository Users { get; }
        IProjectRepository Projects { get; }
        ITaskRepository Tasks { get; }
        IRepository<Role> Roles { get; }
        IRepository<Permission> Permissions { get; }
        IRepository<Document> Documents { get; }
        IRepository<AuditLog> AuditLogs { get; }
        IRepository<Notification> Notifications { get; }

        Task<int> SaveChangesAsync();
        Task BeginTransactionAsync();
        Task CommitTransactionAsync();
        Task RollbackTransactionAsync();
    }
}
