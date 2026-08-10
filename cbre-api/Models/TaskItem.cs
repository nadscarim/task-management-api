using System.ComponentModel.DataAnnotations;
using cbre_api.Models;

namespace cbre_api.Models;

public class TaskItem
{
    public Guid Id { get; set; } = Guid.NewGuid();

    [Required, MaxLength(200)]
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    [Required]
    public TaskPriority Priority { get; set; }

    [MaxLength(100)]
    public string? Category { get; set; }

    [Required]
    public TaskStatus Status { get; set; } = TaskStatus.ToDo;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    [Required]
    public string UserId { get; set; } = string.Empty;
    public ApplicationUser User { get; set; } = null!;
}