using System.Net;
using Hypesoft.Application.Exceptions;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;

namespace Hypesoft.API.Filters;

/// <summary>
/// Filtro que captura CategoryExistsException e retorna 409 Conflict
/// com code, message e existingId para o frontend exibir diálogo "Deseja substituir?".
/// </summary>
public class CategoryExistsExceptionFilter : IExceptionFilter
{
    public void OnException(ExceptionContext context)
    {
        if (context.Exception is CategoryExistsException ex)
        {
            context.Result = new ObjectResult(new
            {
                code = "CategoryExists",
                message = $"Já existe uma categoria com o nome '{ex.ExistingCategory.Name}'. Deseja substituir?",
                existingId = ex.ExistingCategory.Id
            })
            {
                StatusCode = (int)HttpStatusCode.Conflict
            };
            context.ExceptionHandled = true;
        }
    }
}
