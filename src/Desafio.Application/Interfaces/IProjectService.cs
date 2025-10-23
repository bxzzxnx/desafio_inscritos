using Desafio.Application.DTO;
using Desafio.Domain.Entities;

namespace Desafio.Application.Interfaces;

public interface IProjectService
{
    Task<List<Project>> ShowProjects();
    Task<Result<Project>> CreateProject(ProjectRequest request);
}