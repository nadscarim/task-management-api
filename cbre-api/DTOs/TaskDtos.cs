using System.ComponentModel.DataAnnotations;
using cbre_api.Models;

namespace cbre_api.DTOs;

public record TaskListItemDto(
    Guid Id,
    string Title,
    DateTime? DueDate,
    TaskPriority Priority,
    TaskStatus Status
);

public record TaskDetailDto(
    Guid Id,
    string Title,
    string? Description,
    DateTime? DueDate,
    TaskPriority Priority,
    string? Category,
    TaskStatus Status,
    DateTime CreatedAt
);

public record CreateTaskRequest(
    [Required, MaxLength(200)] string Title,
    string? Description,
    DateTime? DueDate,
    [Required] TaskPriority Priority,
    [MaxLength(100)] string? Category
);

public record UpdateTaskRequest(
    [Required, MaxLength(200)] string Title,
    string? Description,
    DateTime? DueDate,
    [Required] TaskPriority Priority,
    [MaxLength(100)] string? Category,
    [Required] TaskStatus Status
);