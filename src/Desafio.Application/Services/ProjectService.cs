using Desafio.Application.DTO;
using Desafio.Application.Interfaces;
using Desafio.Application.Validators;
using Desafio.Domain.Entities;
using Desafio.Domain.Enums;
using Desafio.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Desafio.Application.Services;

public class ProjectService : IProjectService
{
    private readonly AppDbContext _context;

    public ProjectService(AppDbContext context)
    {
        _context = context;
    }

    public async Task<List<Project>> ShowProjects()
    {
        var result = await _context.Projects.ToListAsync();
        return result;
    }

    public async Task<Result<Project>> CreateProject(ProjectRequest request)
    {
        var validator = new ProjectValidator();
        var validatorResult =  await validator.ValidateAsync(request);

        if (!validatorResult.IsValid)
        {
            var errors = validatorResult.Errors.Select(e => e.ErrorMessage).ToList();
            return  Result<Project>.Failure(errors);
        }
        
        var project = new Project
        {
            Name = request.Name,
            Description = request.Description,
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };
        
        await _context.Projects.AddAsync(project);
        await _context.SaveChangesAsync();
        return Result<Project>.Success(project);
    }
}