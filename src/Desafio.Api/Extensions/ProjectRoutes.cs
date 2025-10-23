using Desafio.Application.DTO;
using Desafio.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Desafio.Api.Extensions;

public static class ProjectRoutes
{
    public static void AddProjectRoutes(this WebApplication app)
    {
        var routes = app.MapGroup("/api/projects").WithTags("Projects");

        routes.MapGet("", async (IProjectService service) =>
        {
            var response = await service.ShowProjects();
            return Results.Ok(response);
        });
        
        routes.MapPost("", async (IProjectService service, [FromBody] ProjectRequest project) =>
        {
            var response = await service.CreateProject(project);
            if (!response.IsSuccess)
            {
                return Results.BadRequest(response);
            }
            return Results.Created(string.Empty, response.Value);
        });
    }
}