using Hypesoft.Application.Commands.Products;
using Hypesoft.Application.DTOs;
using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Products;

/// <summary>
/// Handler que atualiza um produto existente.
/// Fluxo: 1) Busca produto | 2) Valida se nova categoria existe | 3) Atualiza campos | 4) Persiste e retorna DTO.
/// Retorna null se produto ou categoria não existirem.
/// </summary>
public class UpdateProductHandler(IProductRepository productRepo, ICategoryRepository categoryRepo)
    : IRequestHandler<UpdateProductCommand, ProductDto?>
{
    public async Task<ProductDto?> Handle(UpdateProductCommand request, CancellationToken ct)
    {
        var existing = await productRepo.GetByIdAsync(request.Id, ct);
        if (existing == null)
            return null;

        var category = await categoryRepo.GetByIdAsync(request.CategoryId, ct);
        if (category == null)
            return null;

        existing.Name = request.Name;
        existing.Description = request.Description;
        existing.Price = request.Price;
        existing.CategoryId = request.CategoryId;
        existing.StockQuantity = request.StockQuantity;
        existing.UpdatedAt = DateTime.UtcNow;

        var updated = await productRepo.UpdateAsync(existing, ct);
        return updated != null ? MapToDto(updated, category.Name) : null;
    }

    /// <summary>Converte entidade Product em ProductDto para resposta da API.</summary>
    private static ProductDto MapToDto(Product p, string categoryName) =>
        new(p.Id, p.Name, p.Description, p.Price, p.CategoryId, categoryName, p.StockQuantity, p.CreatedAt, p.UpdatedAt);
}
