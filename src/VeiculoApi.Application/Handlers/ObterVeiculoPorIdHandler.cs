using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using VeiculoApi.Application.Common;
using VeiculoApi.Application.DTOs;
using VeiculoApi.Application.Queries;
using VeiculoApi.Domain.Interfaces;

namespace VeiculoApi.Application.Handlers;

public sealed class ObterVeiculoPorIdHandler : IRequestHandler<ObterVeiculoPorIdQuery, Result<VeiculoResponse>>
{
    private readonly ILogger<ObterVeiculoPorIdHandler> _logger;
    private readonly IVeiculoRepository _repository;
    private readonly IMapper _mapper;

    public ObterVeiculoPorIdHandler(
        ILogger<ObterVeiculoPorIdHandler> logger,
        IVeiculoRepository repository,
        IMapper mapper)
    {
        _logger = logger;
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<VeiculoResponse>> Handle(
        ObterVeiculoPorIdQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Obtendo veículo por Id: {VeiculoId}", request.Id);

        try
        {
            var veiculo = await _repository.ObterPorIdAsync(request.Id, cancellationToken);

            if (veiculo is null)
            {
                _logger.LogWarning("Veículo não encontrado. Id: {VeiculoId}", request.Id);
                return Result<VeiculoResponse>.Falha(Erros.Veiculo.NaoEncontrado(request.Id));
            }

            var response = _mapper.Map<VeiculoResponse>(veiculo);

            _logger.LogDebug("Veículo encontrado. Id: {VeiculoId}, Modelo: {Modelo}", veiculo.Id, veiculo.Modelo);

            return Result<VeiculoResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao obter veículo. Id={VeiculoId}", request.Id);

            return Result<VeiculoResponse>.Fail("Não foi possível obter o veículo. Tente novamente mais tarde.");
        }
    }
}
