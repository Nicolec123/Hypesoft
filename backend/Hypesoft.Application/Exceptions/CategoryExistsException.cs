using Hypesoft.Application.DTOs;

namespace Hypesoft.Application.Exceptions;

/// <summary>
/// Exceção lançada quando se tenta criar uma categoria com nome que já existe.
/// Permite ao frontend exibir diálogo "Deseja substituir?" e chamar PUT com o existingId.
/// </summary>
public class CategoryExistsException(CategoryDto existing) : Exception
{
    public CategoryDto ExistingCategory { get; } = existing;
}
