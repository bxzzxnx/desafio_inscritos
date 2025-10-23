using Desafio.Application.DTO;
using Desafio.Application.Interfaces;
using Desafio.Application.Validators;
using Desafio.Domain.Entities;
using Desafio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Application.Services;

public class TaskService : ITaskService
{
    private readonly AppDbContext _context;

    public TaskService(AppDbContext context)
    {
        _context = context;
    }

    
    public async Task<Result<TaskResponse>> CreateTask(TaskRequest request)
    {
        var validator = new TaskValidator();
        var validatorResult =  await validator.ValidateAsync(request);

        var project = await _context.Projects.FirstOrDefaultAsync(p => p.Id == request.ProjectId);
        if (project == null)
        {
            return Result<TaskResponse>.Failure("Project not found");
        }
        
        if (!validatorResult.IsValid)
        {
            var errors = validatorResult.Errors.Select(x => x.ErrorMessage).ToList();
            return Result<TaskResponse>.Failure(errors);
        }
        var task = new Tasks
        {
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            DueDate = request.DueDate,
            ProjectId = request.ProjectId
        };

        var taskResult = new TaskResponse(
            task.Id,
            task.Title, 
            task.Description, 
            task.Status, 
            task.Priority, 
            task.DueDate
        );
        
        await _context.Tasks.AddAsync(task);
        await _context.SaveChangesAsync();
        return Result<TaskResponse>.Success(taskResult);
    }

    public async Task<TaskResponse?> UpdateTaskStatus(Guid id, StatusRequest request)
    {
        var task = await GetTask(id);
        if (task == null)
        {
            return null;
        }
        task.Status = request.Status;
        await _context.SaveChangesAsync();
        var result = new TaskResponse(task.Id, task.Title, task.Description, task.Status, task.Priority, task.DueDate);
        return result;
    }

    public async Task<List<TaskResponse>> ShowTask(string? status, string? prioriry ,Guid? projectId)
    {
        var query = _context.Tasks.AsQueryable();
        if (projectId != null)
        {
            query = query.Where(t => t.ProjectId ==  projectId);
        }

        if (!string.IsNullOrEmpty(prioriry))
        {
            query = query.Where(t => t.Priority.ToString().ToLower() == prioriry.ToLower());
        }
        
        if (!string.IsNullOrEmpty(status))
        {
            query = query.Where(t => t.Status.ToString().ToLower() == status.ToLower());
        }

        var result  = query
            .Select(t => new TaskResponse(t.Id, t.Title, t.Description, t.Status, t.Priority, t.DueDate));
        return await result.ToListAsync();
    }
    
    public async Task<Tasks?> GetTask(Guid id)
    {
        return await _context.Tasks.FirstOrDefaultAsync(t => t.Id == id);
    }

    public async Task DeleteTask(Tasks task)
    {
        _context.Tasks.Remove(task);
        await _context.SaveChangesAsync();
    }

}