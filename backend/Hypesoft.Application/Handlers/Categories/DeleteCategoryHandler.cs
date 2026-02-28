using Hypesoft.Application.Commands.Categories;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Categories;

/// <summary>
/// Handler que remove uma categoria do banco de dados.
/// Fluxo: Delega ao repositório DeleteAsync. Retorna true se removida, false se não encontrada.
/// </summary>
public class DeleteCategoryHandler(ICategoryRepository categoryRepo)
    : IRequestHandler<DeleteCategoryCommand, bool>
{
    public Task<bool> Handle(DeleteCategoryCommand request, CancellationToken ct) =>
        categoryRepo.DeleteAsync(request.Id, ct);
}
