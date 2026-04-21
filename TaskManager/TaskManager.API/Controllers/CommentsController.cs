using Microsoft.AspNetCore.Mvc;
using TaskManager.Domain.Entities;
using TaskManager.Domain.Interfaces;

namespace TaskManager.API.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CommentsController : ControllerBase
{
    private readonly ICommentRepository _commentRepository;

    public CommentsController(ICommentRepository commentRepository)
    {
        _commentRepository = commentRepository;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TaskComment>>> GetAll()
    {
        var comments = await _commentRepository.GetAllAsync();
        return Ok(comments);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<TaskComment>> GetById(Guid id)
    {
        var comment = await _commentRepository.GetByIdAsync(id);

        if (comment == null)
            return NotFound();

        return Ok(comment);
    }

    [HttpGet("task/{taskId}")]
    public async Task<ActionResult<IEnumerable<TaskComment>>> GetByTask(Guid taskId)
    {
        var comments = await _commentRepository.GetByTaskIdAsync(taskId);
        return Ok(comments);
    }

    [HttpGet("user/{userId}")]
    public async Task<ActionResult<IEnumerable<TaskComment>>> GetByUser(Guid userId)
    {
        var comments = await _commentRepository.GetByUserIdAsync(userId);
        return Ok(comments);
    }

    [HttpPost]
    public async Task<ActionResult<TaskComment>> Create(CreateCommentRequest request)
    {
        var comment = new TaskComment
        {
            Content = request.Content,
            TaskId = request.TaskId,
            UserId = request.UserId,
            CreatedBy = "System"
        };

        var createdComment = await _commentRepository.AddAsync(comment);

        return CreatedAtAction(nameof(GetById), new { id = createdComment.Id }, createdComment);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult> Update(Guid id, UpdateCommentRequest request)
    {
        var comment = await _commentRepository.GetByIdAsync(id);

        if (comment == null)
            return NotFound();

        comment.Content = request.Content;
        comment.UpdatedBy = "System";

        await _commentRepository.UpdateAsync(comment);

        return NoContent();
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(Guid id)
    {
        var comment = await _commentRepository.GetByIdAsync(id);

        if (comment == null)
            return NotFound();

        await _commentRepository.DeleteAsync(id);

        return NoContent();
    }
}

// DTOs
public record CreateCommentRequest(
    string Content,
    Guid TaskId,
    Guid UserId
);

public record UpdateCommentRequest(
    string Content
);