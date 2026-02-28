using FluentValidation;
using Hypesoft.Application.Commands.Products;

namespace Hypesoft.Application.Validators;

/// <summary>
/// Valida UpdateStockCommand antes do UpdateStockHandler.
/// Regras: ProductId obrigatório, Quantity >= 0.
/// </summary>
public class UpdateStockValidator : AbstractValidator<UpdateStockCommand>
{
    public UpdateStockValidator()
    {
        RuleFor(x => x.ProductId)
            .NotEmpty().WithMessage("ID do produto é obrigatório");

        RuleFor(x => x.Quantity)
            .GreaterThanOrEqualTo(0).WithMessage("Quantidade deve ser maior ou igual a zero");
    }
}
