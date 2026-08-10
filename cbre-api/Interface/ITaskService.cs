using cbre_api.DTOs;
using cbre_api.Services;

namespace cbre_api.Interface;

public interface ITaskService
{
    Task<ServiceResult<List<TaskListItemDto>>> GetAllAsync(string userId);
    Task<ServiceResult<TaskDetailDto>> GetByIdAsync(Guid id, string userId);
    Task<ServiceResult<TaskDetailDto>> CreateAsync(string userId, CreateTaskRequest request);
    Task<ServiceResult<TaskDetailDto>> UpdateAsync(Guid id, string userId, UpdateTaskRequest request);
    Task<ServiceResult<bool>> DeleteAsync(Guid id, string userId);
}