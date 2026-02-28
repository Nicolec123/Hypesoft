using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Dashboard;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Dashboard;

/// <summary>
/// Handler que monta os dados do dashboard.
/// Usa agregação para totais (não carrega todos os produtos). Carrega categorias uma vez para evitar N+1.
/// </summary>
public class GetDashboardHandler(IProductRepository productRepo, ICategoryRepository categoryRepo)
    : IRequestHandler<GetDashboardQuery, DashboardDto>
{
    public async Task<DashboardDto> Handle(GetDashboardQuery request, CancellationToken ct)
    {
        var (totalProducts, totalStockValue) = await productRepo.GetDashboardTotalsAsync(ct);
        var lowStock = await productRepo.GetLowStockAsync(10, ct);
        var byCategory = await productRepo.GetProductsByCategoryAsync(ct);

        var categories = await categoryRepo.GetAllAsync(ct);
        var categoryNames = categories.ToDictionary(c => c.Id, c => c.Name);

        var lowStockDtos = lowStock.Select(p => new ProductDto(
            p.Id, p.Name, p.Description, p.Price, p.CategoryId,
            categoryNames.GetValueOrDefault(p.CategoryId),
            p.StockQuantity, p.CreatedAt, p.UpdatedAt)).ToList();

        var categoryCounts = byCategory.Select(x => new CategoryCountDto(
            x.CategoryId,
            categoryNames.GetValueOrDefault(x.CategoryId) ?? x.CategoryId,
            x.Count)).ToList();

        return new DashboardDto(totalProducts, totalStockValue, lowStockDtos, categoryCounts);
    }
}
