using cbre_api.DTOs;
using cbre_api.Interface;
using cbre_api.Models;

namespace cbre_api.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;

    public TaskService(ITaskRepository taskRepository)
    {
        _taskRepository = taskRepository;
    }

    public async Task<ServiceResult<List<TaskListItemDto>>> GetAllAsync(string userId)
    {
        var tasks = await _taskRepository.GetAllForUserAsync(userId);

        var dtos = tasks.Select(t => new TaskListItemDto(
            t.Id,
            t.Title,
            t.DueDate,
            t.Priority,
            t.Status
        )).ToList();

        return ServiceResult<List<TaskListItemDto>>.Success(dtos);
    }

    public async Task<ServiceResult<TaskDetailDto>> GetByIdAsync(Guid id, string userId)
    {
        var task = await _taskRepository.GetByIdForUserAsync(id, userId);

        if (task is null)
            return ServiceResult<TaskDetailDto>.Fail(ServiceErrorType.NotFound, "Task not found.");

        var dto = new TaskDetailDto(
            task.Id,
            task.Title,
            task.Description,
            task.DueDate,
            task.Priority,
            task.Category,
            task.Status,
            task.CreatedAt
        );

        return ServiceResult<TaskDetailDto>.Success(dto);
    }

    public async Task<ServiceResult<TaskDetailDto>> CreateAsync(string userId, CreateTaskRequest request)
    {
        var task = new TaskItem
        {
            Title = request.Title,
            Description = request.Description,
            DueDate = request.DueDate,
            Priority = request.Priority,
            Category = request.Category,
            Status = TaskStatus.ToDo, 
            UserId = userId
        };

        await _taskRepository.AddAsync(task);
        await _taskRepository.SaveChangesAsync();

        return ServiceResult<TaskDetailDto>.Success(ToDetailDto(task));
    }

    public async Task<ServiceResult<TaskDetailDto>> UpdateAsync(Guid id, string userId, UpdateTaskRequest request)
    {
        var task = await _taskRepository.GetByIdForUserAsync(id, userId);

        if (task is null)
            return ServiceResult<TaskDetailDto>.Fail(ServiceErrorType.NotFound, "Task not found.");

        task.Title = request.Title;
        task.Description = request.Description;
        task.DueDate = request.DueDate;
        task.Priority = request.Priority;
        task.Category = request.Category;
        task.Status = request.Status;

        _taskRepository.Update(task);
        await _taskRepository.SaveChangesAsync();

        return ServiceResult<TaskDetailDto>.Success(ToDetailDto(task));
    }

    public async Task<ServiceResult<bool>> DeleteAsync(Guid id, string userId)
    {
        var task = await _taskRepository.GetByIdForUserAsync(id, userId);

        if (task is null)
            return ServiceResult<bool>.Fail(ServiceErrorType.NotFound, "Task not found.");

        _taskRepository.Delete(task);
        await _taskRepository.SaveChangesAsync();

        return ServiceResult<bool>.Success(true);
    }

    private static TaskDetailDto ToDetailDto(TaskItem task) => new(
        task.Id,
        task.Title,
        task.Description,
        task.DueDate,
        task.Priority,
        task.Category,
        task.Status,
        task.CreatedAt
    );
}