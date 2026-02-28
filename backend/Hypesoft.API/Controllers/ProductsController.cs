using Hypesoft.Application.Commands.Products;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Products;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hypesoft.API.Controllers;

/// <summary>
/// Controller responsável pelas operações CRUD de produtos.
/// Fluxo: Recebe requisições HTTP → Envia Command/Query ao MediatR → Retorna resposta JSON.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Lista produtos com paginação, busca por nome e filtro por categoria.
    /// Fluxo: GET /api/products?page=1&pageSize=10&search=&categoryId= → GetProductsQuery → GetProductsHandler → MongoDB.
    /// Retorna { items, totalCount, page, pageSize, totalPages }.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<PagedResultDto<ProductDto>>> Get(
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 10,
        [FromQuery] string? search = null,
        [FromQuery] string? categoryId = null,
        CancellationToken ct = default)
    {
        var result = await mediator.Send(new GetProductsQuery(page, pageSize, search, categoryId), ct);
        return Ok(result);
    }

    /// <summary>
    /// Busca um produto específico pelo ID.
    /// Fluxo: GET /api/products/{id} → GetProductQuery → GetProductHandler → MongoDB.
    /// Retorna 404 se o produto não existir.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetById(string id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetProductQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Cria um novo produto.
    /// Fluxo: POST /api/products → CreateProductCommand → ValidationBehavior (FluentValidation) → CreateProductHandler → MongoDB.
    /// Valida se a categoria existe antes de criar. Retorna 201 Created ou 400 se categoria não encontrada.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<ProductDto>> Create([FromBody] CreateProductDto dto, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateProductCommand(
            dto.Name, dto.Description, dto.Price, dto.CategoryId, dto.StockQuantity), ct);
        return result is null ? BadRequest("Categoria não encontrada") : CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Atualiza um produto existente (nome, descrição, preço, categoria, estoque).
    /// Fluxo: PUT /api/products/{id} → UpdateProductCommand → ValidationBehavior → UpdateProductHandler → MongoDB.
    /// Retorna 404 se o produto não existir.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> Update(string id, [FromBody] UpdateProductDto dto, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateProductCommand(
            id, dto.Name, dto.Description, dto.Price, dto.CategoryId, dto.StockQuantity), ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Atualiza apenas a quantidade em estoque de um produto.
    /// Fluxo: PATCH /api/products/{id}/stock → UpdateStockCommand → ValidationBehavior → UpdateStockHandler → MongoDB.
    /// Útil para ajustes rápidos de inventário sem alterar outros dados.
    /// </summary>
    [HttpPatch("{id}/stock")]
    public async Task<ActionResult<ProductDto>> UpdateStock(string id, [FromBody] UpdateStockRequest request, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateStockCommand(id, request.Quantity), ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Remove um produto do sistema.
    /// Fluxo: DELETE /api/products/{id} → DeleteProductCommand → DeleteProductHandler → MongoDB.
    /// Retorna 204 NoContent em sucesso ou 404 se não encontrado.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteProductCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}

/// <summary>
/// DTO para requisição de atualização de estoque.
/// Contém apenas a nova quantidade desejada.
/// </summary>
public record UpdateStockRequest(int Quantity);
