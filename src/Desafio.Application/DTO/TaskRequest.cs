using Desafio.Domain.Enums;

namespace Desafio.Application.DTO;

public record TaskRequest(string Title, string Description, Priority Priority, DateTime DueDate, Guid ProjectId);