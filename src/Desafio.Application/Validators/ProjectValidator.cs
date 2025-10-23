using Desafio.Application.DTO;
using FluentValidation;

namespace Desafio.Application.Validators;

public class ProjectValidator : AbstractValidator<ProjectRequest>
{
    public ProjectValidator()
    {
        RuleFor(p => p.Name)
            .NotNull()
            .WithMessage("Nome do projeto é obrigatório")
            .MinimumLength(3)
            .MaximumLength(100)
            .WithMessage("Deve ser de 3 a 100 caracteres");
        RuleFor(p => p.StartDate)
            .NotEmpty()
            .WithMessage("Data de início obrigatória");
    }
}