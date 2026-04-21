using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Enums;
using TaskManager.Domain.Interfaces;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TasksController : ControllerBase
{
    private readonly ITaskRepository _taskRepository;

    public TasksController(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectTask>>> GetAll()
    {
        var tasks = await _taskRepository.GetAllAsync();
        return Ok(tasks);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProjectTask>> GetById(Guid id)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
            return NotFound();

        return Ok(task);
    }

    [HttpGet("project/{projectId}")]
    public async Task<ActionResult<IEnumerable<ProjectTask>>> GetByProject(Guid projectId)
    {
        var tasks = await _taskRepository.GetByProjectIdAsync(projectId);
        return Ok(tasks);
    }

    [HttpGet("assigned/{userId}")]
    public async Task<ActionResult<IEnumerable<ProjectTask>>> GetByAssignedUser(Guid userId)
    {
        var tasks = await _taskRepository.GetByAssignedUserIdAsync(userId);
        return Ok(tasks);
    }

    [HttpGet("status/{status}")]
    public async Task<ActionResult<IEnumerable<ProjectTask>>> GetByStatus(Domain.Enums.TaskStatus status)
    {
        var tasks = await _taskRepository.GetByStatusAsync((System.Threading.Tasks.TaskStatus)status);
        return Ok(tasks);
    }

    [HttpGet("priority/{priority}")]
    public async Task<ActionResult<IEnumerable<ProjectTask>>> GetByPriority(TaskPriority priority)
    {
        var tasks = await _taskRepository.GetByPriorityAsync(priority);
        return Ok(tasks);
    }

    [HttpGet("overdue")]
    public async Task<ActionResult<IEnumerable<ProjectTask>>> GetOverdue()
    {
        var tasks = await _taskRepository.GetOverdueTasksAsync();
        return Ok(tasks);
    }

    [HttpPost]
    public async Task<ActionResult<ProjectTask>> Create(CreateTaskRequest request)
    {
        var task = new ProjectTask
        {
            Title = request.Title,
            Description = request.Description,
            Status = request.Status,
            Priority = request.Priority,
            StartDate = request.StartDate,
            DueDate = request.DueDate,
            EstimatedHours = request.EstimatedHours,
            ProjectId = request.ProjectId,
            AssignedToId = request.AssignedToId,
            CreatedBy = "System"
        };

        var createdTask = await _taskRepository.AddAsync(task);

        return CreatedAtAction(nameof(GetById), new { id = createdTask.Id }, createdTask);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, UpdateTaskRequest request)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
            return NotFound();

        task.Title = request.Title;
        task.Description = request.Description;
        task.Status = request.Status;
        task.Priority = request.Priority;
        task.StartDate = request.StartDate;
        task.DueDate = request.DueDate;
        task.EstimatedHours = request.EstimatedHours;
        task.ActualHours = request.ActualHours;
        task.AssignedToId = request.AssignedToId;
        task.UpdatedBy = "System";

        // Si el status es Completed, establecer la fecha de completado
        if (request.Status == Domain.Enums.TaskStatus.Completed && task.CompletedDate == null)
        {
            task.CompletedDate = DateTime.UtcNow;
        }

        await _taskRepository.UpdateAsync(task);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var task = await _taskRepository.GetByIdAsync(id);

        if (task == null)
            return NotFound();

        await _taskRepository.DeleteAsync(id);

        return NoContent();
    }
}

// DTOs
public record CreateTaskRequest(
    string Title,
    string? Description,
    Domain.Enums.TaskStatus Status,
    TaskPriority Priority,
    DateTime? StartDate,
    DateTime? DueDate,
    decimal? EstimatedHours,
    Guid ProjectId,
    Guid? AssignedToId
);

public record UpdateTaskRequest(
    string Title,
    string? Description,
    Domain.Enums.TaskStatus Status,
    TaskPriority Priority,
    DateTime? StartDate,
    DateTime? DueDate,
    decimal? EstimatedHours,
    decimal? ActualHours,
    Guid? AssignedToId
);