using Desafio.Domain.Enums;

namespace Desafio.Application.DTO;

public record TaskResponse(Guid Id, string Title, string Description, Status Status, Priority Priority, DateTime DueDate);