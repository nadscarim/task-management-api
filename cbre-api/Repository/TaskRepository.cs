using cbre_api.Data;
using cbre_api.Interface;
using cbre_api.Models;
using Microsoft.EntityFrameworkCore;

namespace cbre_api.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly AppDbContext _context;

    public TaskRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<TaskItem>> GetAllForUserAsync(string userId) =>
        await _context.Tasks
            .Where(t => t.UserId == userId)
            .OrderByDescending(t => t.CreatedAt)
            .ToListAsync();

    public async Task<TaskItem?> GetByIdForUserAsync(Guid id, string userId) =>
        await _context.Tasks
            .FirstOrDefaultAsync(t => t.Id == id && t.UserId == userId);

    public async Task AddAsync(TaskItem task) =>
        await _context.Tasks.AddAsync(task);

    public void Update(TaskItem task) =>
        _context.Tasks.Update(task);

    public void Delete(TaskItem task) =>
        _context.Tasks.Remove(task);

    public async Task<bool> SaveChangesAsync() =>
        await _context.SaveChangesAsync() > 0;
}