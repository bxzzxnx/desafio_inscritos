using Desafio.Application.DTO;
using Desafio.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Api.Extensions;

public static class TaskRoutes
{
    public static void AddTaskRoutes(this WebApplication app)
    {
        var routes = app.MapGroup("/api/tasks").WithTags("Tasks");
        
        routes.MapGet(
            "/", async (ITaskService service, [FromQuery] string? status = null, [FromQuery] string? priority = null, [FromQuery] Guid? projectId = null) =>
        {
            var response = await service.ShowTask(status, priority, projectId);
            return Results.Ok(response);
        });
        
        routes.MapPost("/", async (ITaskService service, [FromBody] TaskRequest request) =>
        {
            var task = await service.CreateTask(request);
            return !task.IsSuccess ? Results.NotFound() : Results.Created(string.Empty, task.Value);
        });

        routes.MapPut("/{id}/status", async (ITaskService service, [FromQuery] Guid id, [FromBody] StatusRequest request) =>
        {
            var response = await service.UpdateTaskStatus(id,  request);
            return response == null ? Results.NotFound() : Results.Ok(response);
        });
        
        routes.MapDelete("/{id}", async (ITaskService service, [FromQuery] Guid id) =>
        {
            var task = await service.GetTask(id);
            if (task == null) return  Results.NotFound();
            await service.DeleteTask(task);
            return Results.NoContent();
        });
    }
}