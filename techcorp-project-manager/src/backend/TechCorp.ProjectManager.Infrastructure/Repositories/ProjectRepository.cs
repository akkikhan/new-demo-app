using Microsoft.EntityFrameworkCore;
using TechCorp.ProjectManager.Domain.Entities;
using TechCorp.ProjectManager.Domain.Interfaces;
using TechCorp.ProjectManager.Infrastructure.Data;

namespace TechCorp.ProjectManager.Infrastructure.Repositories;

public class ProjectRepository : Repository<Project>, IProjectRepository
{
    public ProjectRepository(ApplicationDbContext context) : base(context)
    {
    }

    public async Task<IEnumerable<Project>> GetUserProjectsAsync(Guid userId)
    {
        return await _dbSet
            .Include(p => p.ProjectManager)
            .Include(p => p.ProjectMembers)
                .ThenInclude(pm => pm.User)
            .Where(p => p.ProjectManagerId == userId || 
                       p.ProjectMembers.Any(pm => pm.UserId == userId))
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Project>> GetProjectsByStatusAsync(string status)
    {
        return await _dbSet
            .Include(p => p.ProjectManager)
            .Include(p => p.ProjectMembers)
                .ThenInclude(pm => pm.User)
            .Where(p => p.Status == status)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<IEnumerable<Project>> GetProjectsByManagerAsync(Guid managerId)
    {
        return await _dbSet
            .Include(p => p.ProjectManager)
            .Include(p => p.ProjectMembers)
                .ThenInclude(pm => pm.User)
            .Where(p => p.ProjectManagerId == managerId)
            .OrderByDescending(p => p.CreatedAt)
            .ToListAsync();
    }

    public async Task<Project?> GetProjectWithMembersAsync(Guid projectId)
    {
        return await _dbSet
            .Include(p => p.ProjectManager)
            .Include(p => p.ProjectMembers)
                .ThenInclude(pm => pm.User)
                    .ThenInclude(u => u.UserRoles)
                        .ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(p => p.Id == projectId);
    }

    public async Task<Project?> GetProjectWithTasksAsync(Guid projectId)
    {
        return await _dbSet
            .Include(p => p.ProjectManager)
            .Include(p => p.Tasks)
                .ThenInclude(t => t.TaskAssignments)
                    .ThenInclude(ta => ta.User)
            .FirstOrDefaultAsync(p => p.Id == projectId);
    }

    public async Task<bool> IsUserProjectMemberAsync(Guid userId, Guid projectId)
    {
        return await _dbSet
            .Where(p => p.Id == projectId)
            .AnyAsync(p => p.ProjectManagerId == userId || 
                          p.ProjectMembers.Any(pm => pm.UserId == userId));
    }

    public async Task<string?> GetUserRoleInProjectAsync(Guid userId, Guid projectId)
    {
        var project = await _dbSet
            .Include(p => p.ProjectMembers)
            .FirstOrDefaultAsync(p => p.Id == projectId);

        if (project == null)
            return null;

        // Check if user is project manager
        if (project.ProjectManagerId == userId)
            return "ProjectManager";

        // Check project member role
        var member = project.ProjectMembers.FirstOrDefault(pm => pm.UserId == userId);
        return member?.Role;
    }
}
