using Hypesoft.Application.DTOs;
using Hypesoft.Application.Queries.Dashboard;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Hypesoft.API.Controllers;

/// <summary>
/// Controller que fornece dados agregados para o painel (dashboard) da aplicação.
/// Fluxo: GET /api/dashboard → GetDashboardQuery → GetDashboardHandler → MongoDB (múltiplas consultas).
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class DashboardController(IMediator mediator) : ControllerBase
{
    /// <summary>
    /// Retorna métricas do dashboard: total de produtos, valor total em estoque,
    /// produtos com estoque baixo (&lt;10) e quantidade por categoria (para gráfico).
    /// Fluxo: GetDashboardHandler busca produtos, aplica agregações e retorna DashboardDto.
    /// </summary>
    [HttpGet]
    public async Task<ActionResult<DashboardDto>> Get(CancellationToken ct)
    {
        var result = await mediator.Send(new GetDashboardQuery(), ct);
        return Ok(result);
    }
}
