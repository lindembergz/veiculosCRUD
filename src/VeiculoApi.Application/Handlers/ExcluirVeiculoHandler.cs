using MediatR;
using Microsoft.Extensions.Logging;
using VeiculoApi.Application.Commands;
using VeiculoApi.Application.Common;
using VeiculoApi.Domain.Interfaces;

namespace VeiculoApi.Application.Handlers;

public sealed class ExcluirVeiculoHandler : IRequestHandler<ExcluirVeiculoCommand, Result<Unit>>
{
    private readonly ILogger<ExcluirVeiculoHandler> _logger;
    private readonly IVeiculoRepository _repository;

    public ExcluirVeiculoHandler(
        ILogger<ExcluirVeiculoHandler> logger,
        IVeiculoRepository repository)
    {
        _logger = logger;
        _repository = repository;
    }

    public async Task<Result<Unit>> Handle(
        ExcluirVeiculoCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando exclusão de veículo. Id: {VeiculoId}", request.Id);

        try
        {
            var existe = await _repository.ExisteAsync(request.Id, cancellationToken);

            if (!existe)
            {
                _logger.LogWarning("Veículo não encontrado para exclusão. Id: {VeiculoId}", request.Id);
                return Result<Unit>.Falha(Erros.Veiculo.NaoEncontrado(request.Id));
            }

            await _repository.ExcluirAsync(request.Id, cancellationToken);

            _logger.LogInformation("Veículo excluído com sucesso. Id: {VeiculoId}", request.Id);

            return Result<Unit>.Ok(Unit.Value);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao excluir veículo. Id={VeiculoId}", request.Id);

            return Result<Unit>.Fail("Não foi possível excluir o veículo. Tente novamente mais tarde.");
        }
    }
}
