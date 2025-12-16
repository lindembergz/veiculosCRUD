using FluentValidation;
using MediatR;
using Microsoft.Extensions.Logging;
using VeiculoApi.Application.Common;

namespace VeiculoApi.Application.Behaviors;

public class ValidacaoBehavior<TRequest, TResponse> : IPipelineBehavior<TRequest, TResponse>
    where TRequest : IRequest<TResponse>
    where TResponse : class
{
    private readonly IEnumerable<IValidator<TRequest>> _validators;
    private readonly ILogger<ValidacaoBehavior<TRequest, TResponse>> _logger;

    public ValidacaoBehavior(IEnumerable<IValidator<TRequest>> validators, ILogger<ValidacaoBehavior<TRequest, TResponse>> logger)
    {
        _validators = validators;
        _logger = logger;
    }

    public async Task<TResponse> Handle(TRequest request, RequestHandlerDelegate<TResponse> next, CancellationToken cancellationToken)
    {
        var requestName = typeof(TRequest).Name;

        if (!_validators.Any())
        {
            _logger.LogDebug("Nenhum validador encontrado para {RequestName}", requestName);
            return await next();
        }

        _logger.LogDebug("Validando {RequestName} com {ValidatorCount} validador(es)", requestName, _validators.Count());

        var context = new ValidationContext<TRequest>(request);

        var validationResults = await Task.WhenAll(
            _validators.Select(v => v.ValidateAsync(context, cancellationToken)));

        var failures = validationResults
            .SelectMany(r => r.Errors)
            .Where(f => f != null)
            .ToList();

        if (failures.Count != 0)
        {
            var errorMessages = string.Join("; ", failures.Select(f => f.ErrorMessage));
            _logger.LogWarning("Validação falhou para {RequestName}: {Errors}", requestName, errorMessages);
            
            var erro = Erros.Veiculo.ValidacaoFalhou(errorMessages);

            // Check if TResponse is a Result<T> type
            var responseType = typeof(TResponse);
            if (responseType.IsGenericType && responseType.GetGenericTypeDefinition() == typeof(Result<>))
            {
                var innerType = responseType.GetGenericArguments()[0];
                var falhaMethod = responseType.GetMethod("Falha");
                if (falhaMethod != null)
                {
                    return (TResponse)falhaMethod.Invoke(null, new object[] { erro })!;
                }
            }
        }

        _logger.LogDebug("Validação bem-sucedida para {RequestName}", requestName);
        return await next();
    }
}
