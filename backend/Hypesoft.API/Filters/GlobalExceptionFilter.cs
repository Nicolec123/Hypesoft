using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Hypesoft.API.Filters;

/// <summary>
/// Filtro global que captura exceções não tratadas e retorna 500 Internal Server Error.
/// Não trata ValidationException nem CategoryExistsException — esses são tratados por filtros específicos.
/// Em produção, evita expor stack trace ao cliente.
/// </summary>
public class GlobalExceptionFilter : IExceptionFilter
{
    private readonly IHostEnvironment _env;

    public GlobalExceptionFilter(IHostEnvironment env) => _env = env;

    public void OnException(ExceptionContext context)
    {
        // Já tratado por ValidationExceptionFilter ou CategoryExistsExceptionFilter
        if (context.ExceptionHandled)
            return;

        if (context.Exception is ValidationException or Hypesoft.Application.Exceptions.CategoryExistsException)
            return;

        var traceId = context.HttpContext.TraceIdentifier;
        var isDev = _env.IsDevelopment();

        context.Result = new ObjectResult(new
        {
            message = isDev ? context.Exception.Message : "Erro interno do servidor",
            traceId,
            detail = isDev ? context.Exception.StackTrace : (string?)null
        })
        {
            StatusCode = (int)HttpStatusCode.InternalServerError
        };
        context.ExceptionHandled = true;
    }
}
