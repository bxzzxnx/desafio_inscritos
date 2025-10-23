using System.ComponentModel.DataAnnotations;

namespace Desafio.Domain.Entities;

public class Project
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    [MinLength(3)] [MaxLength(100)] 
    public string Name { get; init; } = string.Empty;
    public string? Description { get; init; }
    public DateTime StartDate { get; init; } = DateTime.UtcNow;
    public DateTime? EndDate { get; init; }
}