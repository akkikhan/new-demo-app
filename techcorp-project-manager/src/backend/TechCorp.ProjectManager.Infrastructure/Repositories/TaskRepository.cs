using Microsoft.EntityFrameworkCore;
using TechCorp.ProjectManager.Domain.Entities;
using TechCorp.ProjectManager.Domain.Interfaces;
using TechCorp.ProjectManager.Infrastructure.Data;
using TaskStatus = TechCorp.ProjectManager.Domain.Entities.TaskStatus;

namespace TechCorp.ProjectManager.Infrastructure.Repositories;

public class TaskRepository : Repository<ProjectTask>, ITaskRepository
{
    public TaskRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<ProjectTask>> GetProjectTasksAsync(Guid projectId)
    {
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.Project)
            .Include(t => t.ParentTask)
            .Where(t => t.ProjectId == projectId)
            .OrderBy(t => t.Priority)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectTask>> GetUserTasksAsync(Guid userId)
    {
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.Project)
            .Include(t => t.ParentTask)
            .Where(t => t.TaskAssignments.Any(ta => ta.UserId == userId && ta.IsActive))
            .OrderBy(t => t.Priority)
            .ThenBy(t => t.DueDate)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectTask>> GetTasksByStatusAsync(string status)
    {
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.Project)
            .Where(t => t.Status == status)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync()
    {
        var today = DateTime.UtcNow.Date;
        
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.Project)
            .Where(t => t.DueDate.HasValue && 
                       t.DueDate.Value.Date < today && 
                       t.Status != TaskStatus.Done && 
                       t.Status != TaskStatus.Cancelled)
            .OrderBy(t => t.DueDate)
            .ToListAsync();
    }

    public async Task<ProjectTask?> GetTaskWithCommentsAsync(Guid taskId)
    {
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.Project)
            .Include(t => t.ParentTask)
            .Include(t => t.TaskComments)
                .ThenInclude(c => c.User)
            .FirstOrDefaultAsync(t => t.Id == taskId);
    }

    public async Task<ProjectTask?> GetTaskWithAssignmentsAsync(Guid taskId)
    {
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.Project)
                .ThenInclude(p => p.ProjectMembers)
                    .ThenInclude(pm => pm.User)
            .Include(t => t.ParentTask)
            .FirstOrDefaultAsync(t => t.Id == taskId);
    }

    public async Task<IEnumerable<ProjectTask>> GetSubTasksAsync(Guid parentTaskId)
    {
        return await _dbSet
            .Include(t => t.TaskAssignments)
                .ThenInclude(ta => ta.User)
            .Include(t => t.Project)
            .Where(t => t.ParentTaskId == parentTaskId)
            .OrderBy(t => t.Priority)
            .ThenByDescending(t => t.CreatedAt)
            .ToListAsync();
    }
}
