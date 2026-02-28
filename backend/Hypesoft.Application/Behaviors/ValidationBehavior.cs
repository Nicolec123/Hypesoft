using FluentValidation;
using MediatR;

namespace Hypesoft.Application.Behaviors;

/// <summary>
/// Pipeline behavior do MediatR que executa validação FluentValidation antes do Handler.
/// Fluxo: 1) Coleta validators do request | 2) Executa todos em paralelo | 3) Se houver erros, lança ValidationException |
/// 4) Se válido, chama next() (o Handler). ValidationExceptionFilter converte erros em 400 BadRequest.
/// </summary>
public class ValidationBehavior<TRequest, TResponse>(IEnumerable<IValidator<TRequest>> validators)
    : IPipelineBehavior<TRequest, TResponse> where TRequest : IRequest<TResponse>
{
    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken ct)
    {
        if (validators is not IValidator<TRequest>[] validatorArray || validatorArray.Length == 0)
            return await next();

        var context = new ValidationContext<TRequest>(request);
        var failures = (await Task.WhenAll(validatorArray.Select(v => v.ValidateAsync(context, ct))))
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
            throw new ValidationException(failures);

        return await next();
    }
}
