using System.ComponentModel.DataAnnotations;
using Desafio.Domain.Enums;

namespace Desafio.Domain.Entities;

public class Tasks
{
    public Guid Id { get; init; } = Guid.CreateVersion7();
    [MinLength(5)] [MaxLength(150)] 
    public string Title { get; init; } = string.Empty;
    public string Description { get; init; } = string.Empty;
    public Status Status { get; set; } = Status.Todo;
    public Priority Priority { get; init; }
    public DateTime DueDate { get; init; }
    public Project? Project { get; init; }
    public Guid ProjectId { get; init; }
}