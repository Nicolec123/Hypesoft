using FluentValidation;
using Hypesoft.Application.Commands.Categories;

namespace Hypesoft.Application.Validators;

/// <summary>
/// Valida CreateCategoryCommand antes do CreateCategoryHandler.
/// Regras: Nome obrigatório (máx 100 chars), Descrição opcional (máx 500 chars).
/// </summary>
public class CreateCategoryValidator : AbstractValidator<CreateCategoryCommand>
{
    public CreateCategoryValidator()
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage("Nome da categoria é obrigatório")
            .MaximumLength(100).WithMessage("Nome deve ter no máximo 100 caracteres");

        RuleFor(x => x.Description)
            .MaximumLength(500).When(x => x.Description != null)
            .WithMessage("Descrição deve ter no máximo 500 caracteres");
    }
}
