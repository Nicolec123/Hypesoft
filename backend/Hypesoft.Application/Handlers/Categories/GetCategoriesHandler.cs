using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Categories;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Categories;

/// <summary>
/// Handler que lista todas as categorias cadastradas.
/// Fluxo: Busca todas no repositório e converte para lista de CategoryDto.
/// </summary>
public class GetCategoriesHandler(ICategoryRepository categoryRepo)
    : IRequestHandler<GetCategoriesQuery, IReadOnlyList<CategoryDto>>
{
    public async Task<IReadOnlyList<CategoryDto>> Handle(GetCategoriesQuery request, CancellationToken ct)
    {
        var categories = await categoryRepo.GetAllAsync(ct);
        return categories.Select(c => new CategoryDto(c.Id, c.Name, c.Description, c.CreatedAt)).ToList();
    }
}
