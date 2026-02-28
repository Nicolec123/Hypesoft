using Hypesoft.Application.DTOs;
using MediatR;

namespace Hypesoft.Application.Queries.Categories;

public record GetCategoriesQuery : IRequest<IReadOnlyList<CategoryDto>>;
