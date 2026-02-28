using Hypesoft.Application.Commands.Products;
using Hypesoft.Application.DTOs;
using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Products;

/// <summary>
/// Handler responsável por criar um novo produto.
/// Fluxo: 1) Valida se a categoria existe | 2) Cria entidade Product | 3) Persiste no MongoDB | 4) Retorna DTO.
/// Retorna null se a categoria não existir (regra de negócio).
/// </summary>
public class CreateProductHandler(IProductRepository productRepo, ICategoryRepository categoryRepo)
    : IRequestHandler<CreateProductCommand, ProductDto?>
{
    public async Task<ProductDto?> Handle(CreateProductCommand request, CancellationToken ct)
    {
        var category = await categoryRepo.GetByIdAsync(request.CategoryId, ct);
        if (category == null)
            return null;

        var product = new Product
        {
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            CategoryId = request.CategoryId,
            StockQuantity = request.StockQuantity
        };

        var created = await productRepo.CreateAsync(product, ct);
        return MapToDto(created, category.Name);
    }

    /// <summary>Converte entidade Product em ProductDto para resposta da API.</summary>
    private static ProductDto MapToDto(Product p, string categoryName) =>
        new(p.Id, p.Name, p.Description, p.Price, p.CategoryId, categoryName, p.StockQuantity, p.CreatedAt, p.UpdatedAt);
}
