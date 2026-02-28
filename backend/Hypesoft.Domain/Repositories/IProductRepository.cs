using Hypesoft.Domain.Entities;

namespace Hypesoft.Domain.Repositories;

public interface IProductRepository
{
    Task<Product?> GetByIdAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetAllAsync(int page, int pageSize, string? search, string? categoryId, CancellationToken ct = default);
    Task<int> CountAsync(string? search, string? categoryId, CancellationToken ct = default);
    Task<Product> CreateAsync(Product product, CancellationToken ct = default);
    Task<Product?> UpdateAsync(Product product, CancellationToken ct = default);
    Task<bool> DeleteAsync(string id, CancellationToken ct = default);
    Task<IReadOnlyList<Product>> GetLowStockAsync(int threshold = 10, CancellationToken ct = default);
    Task<IReadOnlyList<(string CategoryId, int Count)>> GetProductsByCategoryAsync(CancellationToken ct = default);
    /// <summary>Totais para dashboard sem carregar todos os produtos (agregação no banco).</summary>
    Task<(int TotalCount, decimal TotalStockValue)> GetDashboardTotalsAsync(CancellationToken ct = default);
    /// <summary>Cria índices para consultas (CategoryId, StockQuantity, Name).</summary>
    Task EnsureIndexesAsync(CancellationToken ct = default);
}
