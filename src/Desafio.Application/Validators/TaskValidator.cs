using Desafio.Application.DTO;
using FluentValidation;

namespace Desafio.Application.Validators;

public class TaskValidator : AbstractValidator<TaskRequest>
{
    public TaskValidator()
    {
        RuleFor(t => t.Title)
            .NotEmpty()
            .WithMessage("Titulo da task não deve ser vazio")
            .MinimumLength(5)
            .MaximumLength(150)
            .WithMessage("Deve ser de 5 a 150 caracteres");
    }
}