using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;

    public ProjectsController(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<Project>>> GetAll()
    {
        var projects = await _projectRepository.GetAllAsync();
        return Ok(projects);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<Project>> GetById(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
            return NotFound();

        return Ok(project);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<Project>>> GetByStatus(ProjectStatus status)
    {
        var projects = await _projectRepository.GetByStatusAsync(status);
        return Ok(projects);
    }

    [HttpGet("creator/{creatorId}")]
    public async Task<ActionResult<IEnumerable<Project>>> GetByCreator(Guid creatorId)
    {
        var projects = await _projectRepository.GetByCreatorIdAsync(creatorId);
        return Ok(projects);
    }

    [HttpGet("member/{memberId}")]
    public async Task<ActionResult<IEnumerable<Project>>> GetByMember(Guid memberId)
    {
        var projects = await _projectRepository.GetProjectsByMemberIdAsync(memberId);
        return Ok(projects);
    }

    [HttpPost]
    public async Task<ActionResult<Project>> Create(CreateProjectRequest request)
    {
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            Status = request.Status,
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            CreatedById = request.CreatedById,
            CreatedBy = "System" // En producción vendría del usuario autenticado
        };

        var createdProject = await _projectRepository.AddAsync(project);

        return CreatedAtAction(nameof(GetById), new { id = createdProject.Id }, createdProject);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, UpdateProjectRequest request)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
            return NotFound();

        project.Name = request.Name;
        project.Description = request.Description;
        project.Status = request.Status;
        project.StartDate = request.StartDate;
        project.EndDate = request.EndDate;
        project.UpdatedBy = "System";

        await _projectRepository.UpdateAsync(project);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var project = await _projectRepository.GetByIdAsync(id);

        if (project == null)
            return NotFound();

        await _projectRepository.DeleteAsync(id);

        return NoContent();
    }

    [HttpPost("{projectId}/members/{userId}")]
    public async Task<ActionResult> AddMember(Guid projectId, Guid userId)
    {
        await _projectRepository.AddMemberToProjectAsync(projectId, userId);
        return Ok();
    }

    [HttpDelete("{projectId}/members/{userId}")]
    public async Task<ActionResult> RemoveMember(Guid projectId, Guid userId)
    {
        await _projectRepository.RemoveMemberFromProjectAsync(projectId, userId);
        return NoContent();
    }
}

// DTOs
public record CreateProjectRequest(
    string Name,
    string? Description,
    ProjectStatus Status,
    DateTime? StartDate,
    DateTime? EndDate,
    Guid CreatedById
);

public record UpdateProjectRequest(
    string Name,
    string? Description,
    ProjectStatus Status,
    DateTime? StartDate,
    DateTime? EndDate
);