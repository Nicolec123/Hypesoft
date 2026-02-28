using Hypesoft.Application.Commands.Categories;
using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Categories;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hypesoft.API.Controllers;

/// <summary>
/// Controller responsável pelas operações CRUD de categorias.
/// Fluxo: Recebe requisições HTTP → Envia Command/Query ao MediatR → Retorna resposta JSON.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class CategoriesController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Lista todas as categorias cadastradas.
    /// Fluxo: GET /api/categories → GetCategoriesQuery → GetCategoriesHandler → MongoDB.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CategoryDto>>> GetAll(CancellationToken ct)
    {
        var result = await mediator.Send(new GetCategoriesQuery(), ct);
        return Ok(result);
    }

    /// <summary>
    /// Busca uma categoria específica pelo ID.
    /// Fluxo: GET /api/categories/{id} → GetCategoryQuery → GetCategoryHandler → MongoDB.
    /// Retorna 404 se a categoria não existir.
    /// </summary>
    [HttpGet("{id}")]
    public async Task<ActionResult<CategoryDto>> GetById(string id, CancellationToken ct)
    {
        var result = await mediator.Send(new GetCategoryQuery(id), ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Cria uma nova categoria.
    /// Fluxo: POST /api/categories → CreateCategoryCommand → ValidationBehavior → CreateCategoryHandler → MongoDB.
    /// Retorna 201 Created com a categoria criada ou 400 BadRequest em caso de erro.
    /// </summary>
    [HttpPost]
    public async Task<ActionResult<CategoryDto>> Create([FromBody] CreateCategoryDto dto, CancellationToken ct)
    {
        var result = await mediator.Send(new CreateCategoryCommand(dto.Name, dto.Description), ct);
        return result is null ? BadRequest() : CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
    }

    /// <summary>
    /// Atualiza uma categoria existente.
    /// Fluxo: PUT /api/categories/{id} → UpdateCategoryCommand → ValidationBehavior → UpdateCategoryHandler → MongoDB.
    /// Retorna 404 se a categoria não existir.
    /// </summary>
    [HttpPut("{id}")]
    public async Task<ActionResult<CategoryDto>> Update(string id, [FromBody] UpdateCategoryDto dto, CancellationToken ct)
    {
        var result = await mediator.Send(new UpdateCategoryCommand(id, dto.Name, dto.Description), ct);
        return result is null ? NotFound() : Ok(result);
    }

    /// <summary>
    /// Remove uma categoria do sistema.
    /// Fluxo: DELETE /api/categories/{id} → DeleteCategoryCommand → DeleteCategoryHandler → MongoDB.
    /// Retorna 204 NoContent em sucesso ou 404 se não encontrada.
    /// </summary>
    [HttpDelete("{id}")]
    public async Task<ActionResult> Delete(string id, CancellationToken ct)
    {
        var deleted = await mediator.Send(new DeleteCategoryCommand(id), ct);
        return deleted ? NoContent() : NotFound();
    }
}
