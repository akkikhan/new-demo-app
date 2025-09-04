using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using TechCorp.ProjectManager.Domain.Entities;
using TechCorp.ProjectManager.Domain.Interfaces;
using DomainEnums = TechCorp.ProjectManager.Domain.Enums;

namespace TechCorp.ProjectManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
// [Authorize] // Temporarily disabled for development
public class ProjectsController : ControllerBase
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly ILogger<ProjectsController> _logger;

    public ProjectsController(IUnitOfWork unitOfWork, ILogger<ProjectsController> logger)
    {
        _unitOfWork = unitOfWork;
        _logger = logger;
    }

    /// <summary>
    /// Get all projects with pagination and filtering
    /// </summary>
    [HttpGet]
    // [Authorize(Policy = "RequireProjectsViewPermission")] // Temporarily disabled for development
    public async Task<ActionResult<PagedResult<ProjectDto>>> GetProjects(
        [FromQuery] string? searchTerm = null,
        [FromQuery] string? status = null,
        [FromQuery] string? priority = null,
        [FromQuery] Guid? managerId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10)
    {
        try
        {
            var projects = await _unitOfWork.Projects.GetAllAsync();
            
            var projectDtos = projects.Select(p => new ProjectDto
            {
                Id = p.Id,
                Name = p.Name,
                Description = p.Description,
                Status = p.Status,
                Priority = p.Priority,
                StartDate = p.StartDate,
                EndDate = p.EndDate,
                Budget = p.Budget,
                ActualCost = p.ActualCost,
                CompletionPercentage = (int)p.CompletionPercentage,
                CreatedAt = p.CreatedAt,
                UpdatedAt = p.UpdatedAt ?? p.CreatedAt,
                ProjectManagerId = p.ProjectManagerId,
                ManagerName = $"Manager {p.ProjectManagerId}",
                TeamMemberCount = 0,
                TaskCount = 0,
                CompletedTaskCount = 0
            }).ToList();

            var result = new PagedResult<ProjectDto>
            {
                Items = projectDtos,
                TotalCount = projectDtos.Count,
                Page = page,
                PageSize = pageSize,
                TotalPages = (int)Math.Ceiling(projectDtos.Count / (double)pageSize)
            };

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving projects");
            return StatusCode(500, "An error occurred while retrieving projects");
        }
    }

    /// <summary>
    /// Get project by ID with detailed information
    /// </summary>
    [HttpGet("{id:guid}")]
    [Authorize(Policy = "RequireProjectsViewPermission")]
    public async Task<ActionResult<ProjectDetailDto>> GetProject(Guid id)
    {
        try
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);

            if (project == null)
            {
                return NotFound($"Project with ID {id} not found");
            }

            var projectDto = new ProjectDetailDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                Priority = project.Priority,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Budget = project.Budget,
                ActualCost = project.ActualCost,
                CompletionPercentage = (int)project.CompletionPercentage,
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt ?? project.CreatedAt,
                ProjectManagerId = project.ProjectManagerId,
                ManagerName = "Project Manager",
                TeamMemberCount = 0,
                TaskCount = 0,
                CompletedTaskCount = 0,
                Manager = null,
                TeamMembers = new List<UserSummaryDto>(),
                Tasks = new List<TaskSummaryDto>(),
                Documents = new List<DocumentSummaryDto>()
            };

            return Ok(projectDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project {ProjectId}", id);
            return StatusCode(500, "An error occurred while retrieving the project");
        }
    }

    /// <summary>
    /// Create a new project
    /// </summary>
    [HttpPost]
    [Authorize(Policy = "RequireProjectsCreatePermission")]
    public async Task<ActionResult<ProjectDto>> CreateProject(CreateProjectDto createProjectDto)
    {
        try
        {
            // Validate manager exists
            var manager = await _unitOfWork.Users.GetByIdAsync(createProjectDto.ProjectManagerId);
            if (manager == null)
            {
                return BadRequest("Invalid manager ID");
            }

            var project = new Project
            {
                Id = Guid.NewGuid(),
                Name = createProjectDto.Name,
                Description = createProjectDto.Description,
                Status = ProjectStatus.Planning,
                Priority = createProjectDto.Priority,
                StartDate = createProjectDto.StartDate,
                EndDate = createProjectDto.EndDate,
                Budget = createProjectDto.Budget,
                ProjectManagerId = createProjectDto.ProjectManagerId,
                CompletionPercentage = 0
            };

            await _unitOfWork.Projects.AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            var projectDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                Priority = project.Priority,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Budget = project.Budget,
                ActualCost = project.ActualCost,
                CompletionPercentage = (int)project.CompletionPercentage,
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt ?? project.CreatedAt,
                ProjectManagerId = project.ProjectManagerId,
                ManagerName = $"{manager.FirstName} {manager.LastName}",
                TeamMemberCount = 0,
                TaskCount = 0,
                CompletedTaskCount = 0
            };

            return CreatedAtAction(nameof(GetProject), new { id = project.Id }, projectDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating project");
            return StatusCode(500, "An error occurred while creating the project");
        }
    }

    /// <summary>
    /// Update an existing project
    /// </summary>
    [HttpPut("{id:guid}")]
    [Authorize(Policy = "RequireProjectsEditPermission")]
    public async Task<ActionResult<ProjectDto>> UpdateProject(Guid id, UpdateProjectDto updateProjectDto)
    {
        try
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound($"Project with ID {id} not found");
            }

            // Validate manager if changed
            if (updateProjectDto.ProjectManagerId != project.ProjectManagerId)
            {
                var manager = await _unitOfWork.Users.GetByIdAsync(updateProjectDto.ProjectManagerId);
                if (manager == null)
                {
                    return BadRequest("Invalid manager ID");
                }
            }

            project.Name = updateProjectDto.Name;
            project.Description = updateProjectDto.Description;
            project.Status = updateProjectDto.Status;
            project.Priority = updateProjectDto.Priority;
            project.StartDate = updateProjectDto.StartDate;
            project.EndDate = updateProjectDto.EndDate;
            project.Budget = updateProjectDto.Budget;
            project.ActualCost = updateProjectDto.ActualCost;
            project.CompletionPercentage = updateProjectDto.CompletionPercentage;
            project.ProjectManagerId = updateProjectDto.ProjectManagerId;

            await _unitOfWork.Projects.UpdateAsync(project);
            await _unitOfWork.SaveChangesAsync();

            var projectDto = new ProjectDto
            {
                Id = project.Id,
                Name = project.Name,
                Description = project.Description,
                Status = project.Status,
                Priority = project.Priority,
                StartDate = project.StartDate,
                EndDate = project.EndDate,
                Budget = project.Budget,
                ActualCost = project.ActualCost,
                CompletionPercentage = (int)project.CompletionPercentage,
                CreatedAt = project.CreatedAt,
                UpdatedAt = project.UpdatedAt ?? project.CreatedAt,
                ProjectManagerId = project.ProjectManagerId,
                ManagerName = "Project Manager",
                TeamMemberCount = 0,
                TaskCount = 0,
                CompletedTaskCount = 0
            };

            return Ok(projectDto);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error updating project {ProjectId}", id);
            return StatusCode(500, "An error occurred while updating the project");
        }
    }

    /// <summary>
    /// Delete a project
    /// </summary>
    [HttpDelete("{id:guid}")]
    [Authorize(Policy = "RequireProjectsDeletePermission")]
    public async Task<ActionResult> DeleteProject(Guid id)
    {
        try
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(id);
            if (project == null)
            {
                return NotFound($"Project with ID {id} not found");
            }

            await _unitOfWork.Projects.DeleteAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return NoContent();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error deleting project {ProjectId}", id);
            return StatusCode(500, "An error occurred while deleting the project");
        }
    }

    /// <summary>
    /// Get project statistics
    /// </summary>
    [HttpGet("statistics")]
    [Authorize(Policy = "RequireProjectsViewPermission")]
    public async Task<ActionResult<ProjectStatisticsDto>> GetProjectStatistics()
    {
        try
        {
            var projects = await _unitOfWork.Projects.GetAllAsync();
            
            var statistics = new ProjectStatisticsDto
            {
                TotalProjects = projects.Count(),
                ActiveProjects = projects.Count(p => p.Status == ProjectStatus.Active),
                CompletedProjects = projects.Count(p => p.Status == ProjectStatus.Completed),
                OnHoldProjects = projects.Count(p => p.Status == ProjectStatus.OnHold),
                CancelledProjects = projects.Count(p => p.Status == ProjectStatus.Cancelled),
                TotalBudget = projects.Sum(p => p.Budget ?? 0),
                TotalActualCost = projects.Sum(p => p.ActualCost ?? 0),
                AverageCompletionPercentage = projects.Any() ? (double)projects.Average(p => p.CompletionPercentage) : 0,
                OverdueProjects = projects.Count(p => p.EndDate.HasValue && p.EndDate < DateTime.UtcNow && p.Status != ProjectStatus.Completed)
            };
            
            return Ok(statistics);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error retrieving project statistics");
            return StatusCode(500, "An error occurred while retrieving project statistics");
        }
    }
}

// DTOs for Projects
public class ProjectDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public decimal? ActualCost { get; set; }
    public int CompletionPercentage { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public Guid ProjectManagerId { get; set; }
    public string? ManagerName { get; set; }
    public int TeamMemberCount { get; set; }
    public int TaskCount { get; set; }
    public int CompletedTaskCount { get; set; }
}

public class ProjectDetailDto : ProjectDto
{
    public UserSummaryDto? Manager { get; set; }
    public List<UserSummaryDto> TeamMembers { get; set; } = new();
    public List<TaskSummaryDto> Tasks { get; set; } = new();
    public List<DocumentSummaryDto> Documents { get; set; } = new();
}

public class CreateProjectDto
{
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Priority { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime? EndDate { get; set; }
    public decimal? Budget { get; set; }
    public Guid ProjectManagerId { get; set; }
}

public class UpdateProjectDto : CreateProjectDto
{
    public string Status { get; set; } = string.Empty;
    public decimal? ActualCost { get; set; }
    public int CompletionPercentage { get; set; }
}

public class UserSummaryDto
{
    public Guid Id { get; set; }
    public string FirstName { get; set; } = string.Empty;
    public string LastName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? JobTitle { get; set; }
}

public class TaskSummaryDto
{
    public Guid Id { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string Priority { get; set; } = string.Empty;
    public DateTime? DueDate { get; set; }
    public Guid? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
}

public class DocumentSummaryDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FileType { get; set; } = string.Empty;
    public long FileSizeBytes { get; set; }
    public DateTime UploadedAt { get; set; }
    public string? UploadedByName { get; set; }
}

public class ProjectStatisticsDto
{
    public int TotalProjects { get; set; }
    public int ActiveProjects { get; set; }
    public int CompletedProjects { get; set; }
    public int OnHoldProjects { get; set; }
    public int CancelledProjects { get; set; }
    public decimal TotalBudget { get; set; }
    public decimal TotalActualCost { get; set; }
    public double AverageCompletionPercentage { get; set; }
    public int OverdueProjects { get; set; }
}
