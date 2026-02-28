using Hypesoft.Application.Commands.Products;
using Hypesoft.Domain.Repositories;
using MediatR;

namespace Hypesoft.Application.Handlers.Products;

/// <summary>
/// Handler que remove um produto do banco de dados.
/// Fluxo: Delega ao repositório DeleteAsync. Retorna true se removido, false se não encontrado.
/// </summary>
public class DeleteProductHandler(IProductRepository productRepo)
    : IRequestHandler<DeleteProductCommand, bool>
{
    public Task<bool> Handle(DeleteProductCommand request, CancellationToken ct) =>
        productRepo.DeleteAsync(request.Id, ct);
}
