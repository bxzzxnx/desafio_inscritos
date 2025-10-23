using Desafio.Application.DTO;
using Desafio.Domain.Entities;
using Desafio.Domain.Enums;

namespace Desafio.Application.Interfaces;

public interface ITaskService
{
    Task<Result<TaskResponse>> CreateTask(TaskRequest request);
    Task<TaskResponse?> UpdateTaskStatus(Guid id, StatusRequest request);
    Task<List<TaskResponse>> ShowTask(string? status, string? priority, Guid? projectId);
    Task DeleteTask(Tasks task);
    Task<Tasks?> GetTask(Guid id);
}