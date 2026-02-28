namespace Hypesoft.Application.DTOs;

public record DashboardDto(
    int TotalProducts,
    decimal TotalStockValue,
    IReadOnlyList<ProductDto> LowStockProducts,
    IReadOnlyList<CategoryCountDto> ProductsByCategory
);

public record CategoryCountDto(string CategoryId, string CategoryName, int Count);
