using System.Security.Claims;
using cbre_api.DTOs;
using cbre_api.Interface;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace cbre_api.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize]
public class TasksController : ControllerBase
{
    private readonly ITaskService _taskService;

    public TasksController(ITaskService taskService)
    {
        _taskService = taskService;
    }

    [HttpGet]
    public async Task<IActionResult> GetAll()
    {
        var result = await _taskService.GetAllAsync(GetUserId());
        return result.Succeeded ? Ok(result.Data) : ToErrorResponse(result.ErrorType, result.Errors);
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id)
    {
        var result = await _taskService.GetByIdAsync(id, GetUserId());
        return result.Succeeded ? Ok(result.Data) : ToErrorResponse(result.ErrorType, result.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateTaskRequest request)
    {
        var result = await _taskService.CreateAsync(GetUserId(), request);
        return result.Succeeded
            ? CreatedAtAction(nameof(GetById), new { id = result.Data!.Id }, result.Data)
            : ToErrorResponse(result.ErrorType, result.Errors);
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, UpdateTaskRequest request)
    {
        var result = await _taskService.UpdateAsync(id, GetUserId(), request);
        return result.Succeeded ? Ok(result.Data) : ToErrorResponse(result.ErrorType, result.Errors);
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        var result = await _taskService.DeleteAsync(id, GetUserId());
        return result.Succeeded ? NoContent() : ToErrorResponse(result.ErrorType, result.Errors);
    }

    private string GetUserId() =>
        User.FindFirstValue(ClaimTypes.NameIdentifier)!;

    private IActionResult ToErrorResponse(Services.ServiceErrorType errorType, IEnumerable<string> errors)
    {
        var payload = new { message = string.Join(" ", errors) };
        return errorType switch
        {
            Services.ServiceErrorType.Unauthorized => Unauthorized(payload),
            Services.ServiceErrorType.ValidationFailed => BadRequest(payload),
            Services.ServiceErrorType.NotFound => NotFound(payload),
            Services.ServiceErrorType.Conflict => Conflict(payload),
            _ => StatusCode(500, payload)
        };
    }
}