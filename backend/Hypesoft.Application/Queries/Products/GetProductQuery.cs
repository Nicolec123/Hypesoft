using Hypesoft.Application.DTOs;
using MediatR;

namespace Hypesoft.Application.Queries.Products;

public record GetProductQuery(string Id) : IRequest<ProductDto?>;
