using System.Net;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Hypesoft.API.Filters;

/// <summary>
/// Filtro que captura ValidationException (do FluentValidation) e retorna 400 BadRequest
/// com os erros agrupados por propriedade. Ex: { "errors": { "Name": ["Nome é obrigatório"] } }.
/// </summary>
public class ValidationExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is ValidationException validationException)
        {
            var errors = validationException.Errors
                .GroupBy(e => e.PropertyName)
                .ToDictionary(g => g.Key, g => g.Select(e => e.ErrorMessage).ToArray());

            context.Result = new ObjectResult(new { errors })
            {
                StatusCode = (int)HttpStatusCode.BadRequest
            };
            context.ExceptionHandled = true;
        }
    }
}
