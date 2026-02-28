using Hypesoft.Application.DTOs;
using MediatR;

namespace Hypesoft.Application.Queries.Categories;

public record GetCategoryQuery(string Id) : IRequest<CategoryDto?>;
