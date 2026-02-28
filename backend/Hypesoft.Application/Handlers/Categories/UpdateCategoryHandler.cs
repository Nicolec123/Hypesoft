using Hypesoft.Application.Commands.Categories;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Exceptions;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Categories;

/// <summary>
/// Handler que atualiza uma categoria existente.
/// Fluxo: 1) Busca categoria | 2) Verifica se novo nome já existe (excluindo a própria) |
/// 3) Atualiza Name e Description | 4) Persiste e retorna CategoryDto.
/// Retorna null se a categoria não existir. Lança CategoryExistsException se nome duplicado.
/// </summary>
public class UpdateCategoryHandler(ICategoryRepository categoryRepo)
    : IRequestHandler<UpdateCategoryCommand, CategoryDto?>
{
    public async Task<CategoryDto?> Handle(UpdateCategoryCommand request, CancellationToken ct)
    {
        var existing = await categoryRepo.GetByIdAsync(request.Id, ct);
        if (existing == null)
            return null;

        var name = request.Name?.Trim() ?? string.Empty;
        var byName = await categoryRepo.GetByNameAsync(name, ct);
        if (byName != null && byName.Id != request.Id)
            throw new CategoryExistsException(new CategoryDto(byName.Id, byName.Name, byName.Description, byName.CreatedAt));

        existing.Name = name;
        existing.Description = request.Description?.Trim();

        var updated = await categoryRepo.UpdateAsync(existing, ct);
        return updated != null ? new CategoryDto(updated.Id, updated.Name, updated.Description, updated.CreatedAt) : null;
    }
}
