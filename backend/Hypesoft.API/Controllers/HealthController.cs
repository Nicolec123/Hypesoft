using Microsoft.AspNetCore.Mvc;

namespace Hypesoft.API.Controllers;

/// <summary>
/// Endpoint de health check para monitoramento da API.
/// Usado por load balancers, Docker e ferramentas de orquestração para verificar se a API está respondendo.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class HealthController : ControllerBase
{
    /// <summary>
    /// Retorna status "healthy" e timestamp UTC.
    /// Fluxo: GET /api/health → resposta imediata (não acessa banco).
    /// </summary>
    [HttpGet]
    public IActionResult Get() => Ok(new { status = "healthy", timestamp = DateTime.UtcNow });
}
