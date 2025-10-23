namespace Desafio.Application.DTO;

public record ProjectRequest(string Name, DateTime StartDate, DateTime? EndDate = null, string? Description = null);