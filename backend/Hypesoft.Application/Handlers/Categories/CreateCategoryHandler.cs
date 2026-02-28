using Hypesoft.Application.Commands.Categories;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Exceptions;
using Hypesoft.Domain.Entities;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Categories;

/// <summary>
/// Handler que cria uma nova categoria.
/// Fluxo: 1) Verifica se nome já existe | 2) Se existir, lança CategoryExistsException (409) |
/// 3) Caso contrário, cria e persiste no MongoDB | 4) Retorna CategoryDto.
/// </summary>
public class CreateCategoryHandler(ICategoryRepository categoryRepo)
    : IRequestHandler<CreateCategoryCommand, CategoryDto?>
{
    public async Task<CategoryDto?> Handle(CreateCategoryCommand request, CancellationToken ct)
    {
        var name = request.Name?.Trim() ?? string.Empty;
        if (string.IsNullOrWhiteSpace(name))
            return null;

        var existing = await categoryRepo.GetByNameAsync(name, ct);
        if (existing != null)
            throw new CategoryExistsException(new CategoryDto(existing.Id, existing.Name, existing.Description, existing.CreatedAt));

        var category = new Category
        {
            Name = name,
            Description = request.Description?.Trim()
        };
        var created = await categoryRepo.CreateAsync(category, ct);
        return new CategoryDto(created.Id, created.Name, created.Description, created.CreatedAt);
    }
}
