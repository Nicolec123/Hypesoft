using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Categories;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Categories;

/// <summary>
/// Handler que busca uma categoria por ID.
/// Fluxo: Busca no repositório e retorna CategoryDto ou null se não encontrada.
/// </summary>
public class GetCategoryHandler(ICategoryRepository categoryRepo)
    : IRequestHandler<GetCategoryQuery, CategoryDto?>
{
    public async Task<CategoryDto?> Handle(GetCategoryQuery request, CancellationToken ct)
    {
        var category = await categoryRepo.GetByIdAsync(request.Id, ct);
        return category != null
            ? new CategoryDto(category.Id, category.Name, category.Description, category.CreatedAt)
            : null;
    }
}
