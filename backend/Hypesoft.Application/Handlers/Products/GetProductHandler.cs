using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Products;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Products;

/// <summary>
/// Handler que busca um produto por ID.
/// Fluxo: 1) Busca produto no repositório | 2) Busca nome da categoria | 3) Retorna ProductDto ou null.
/// </summary>
public class GetProductHandler(IProductRepository productRepo, ICategoryRepository categoryRepo)
    : IRequestHandler<GetProductQuery, ProductDto?>
{
    public async Task<ProductDto?> Handle(GetProductQuery request, CancellationToken ct)
    {
        var product = await productRepo.GetByIdAsync(request.Id, ct);
        if (product == null)
            return null;

        var category = await categoryRepo.GetByIdAsync(product.CategoryId, ct);
        return new ProductDto(
            product.Id, product.Name, product.Description, product.Price,
            product.CategoryId, category?.Name, product.StockQuantity,
            product.CreatedAt, product.UpdatedAt);
    }
}
