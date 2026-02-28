using Hypesoft.Application.Commands.Products;
using Hypesoft.Application.DTOs;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Products;

/// <summary>
/// Handler que atualiza apenas a quantidade em estoque de um produto.
/// Fluxo: 1) Busca produto | 2) Atualiza StockQuantity e UpdatedAt | 3) Persiste | 4) Retorna ProductDto.
/// Usado para ajustes rápidos de inventário sem alterar outros dados.
/// </summary>
public class UpdateStockHandler(IProductRepository productRepo, ICategoryRepository categoryRepo)
    : IRequestHandler<UpdateStockCommand, ProductDto?>
{
    public async Task<ProductDto?> Handle(UpdateStockCommand request, CancellationToken ct)
    {
        var product = await productRepo.GetByIdAsync(request.ProductId, ct);
        if (product == null)
            return null;

        product.StockQuantity = request.Quantity;
        product.UpdatedAt = DateTime.UtcNow;

        var updated = await productRepo.UpdateAsync(product, ct);
        if (updated == null)
            return null;

        var category = await categoryRepo.GetByIdAsync(updated.CategoryId, ct);
        return new ProductDto(
            updated.Id, updated.Name, updated.Description, updated.Price,
            updated.CategoryId, category?.Name, updated.StockQuantity,
            updated.CreatedAt, updated.UpdatedAt);
    }
}
