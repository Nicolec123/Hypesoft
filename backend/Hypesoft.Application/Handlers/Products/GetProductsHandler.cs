using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Products;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Products;

/// <summary>
/// Handler que lista produtos com paginação, busca por nome e filtro por categoria.
/// Fluxo: 1) Conta total (para paginação) | 2) Busca produtos paginados | 3) Resolve nomes das categorias | 4) Monta PagedResultDto.
/// </summary>
public class GetProductsHandler(IProductRepository productRepo, ICategoryRepository categoryRepo)
    : IRequestHandler<GetProductsQuery, PagedResultDto<ProductDto>>
{
    public async Task<PagedResultDto<ProductDto>> Handle(GetProductsQuery request, CancellationToken ct)
    {
        var totalCount = await productRepo.CountAsync(request.Search, request.CategoryId, ct);
        var products = await productRepo.GetAllAsync(request.Page, request.PageSize, request.Search, request.CategoryId, ct);

        var categoryIds = products.Select(p => p.CategoryId).Distinct().ToList();
        var categories = new Dictionary<string, string>();
        foreach (var catId in categoryIds)
        {
            var cat = await categoryRepo.GetByIdAsync(catId, ct);
            if (cat != null)
                categories[catId] = cat.Name;
        }

        var dtos = products.Select(p => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.CategoryId,
            categories.GetValueOrDefault(p.CategoryId), p.StockQuantity,
            p.CreatedAt, p.UpdatedAt)).ToList();

        var totalPages = (int)Math.Ceiling(totalCount / (double)request.PageSize);
        return new PagedResultDto<ProductDto>(dtos, totalCount, request.Page, request.PageSize, totalPages);
    }
}
