using cbre_api.Models;

namespace cbre_api.Interface;

public interface ITaskRepository
{
    Task<List<TaskItem>> GetAllForUserAsync(string userId);
    Task<TaskItem?> GetByIdForUserAsync(Guid id, string userId);
    Task AddAsync(TaskItem task);
    void Update(TaskItem task);
    void Delete(TaskItem task);
    Task<bool> SaveChangesAsync();
}