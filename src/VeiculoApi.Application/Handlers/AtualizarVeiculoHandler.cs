using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using VeiculoApi.Application.Commands;
using VeiculoApi.Application.Common;
using VeiculoApi.Application.DTOs;
using VeiculoApi.Domain.Interfaces;

namespace VeiculoApi.Application.Handlers;

public sealed class AtualizarVeiculoHandler : IRequestHandler<AtualizarVeiculoCommand, Result<VeiculoResponse>>
{
    private readonly ILogger<AtualizarVeiculoHandler> _logger;
    private readonly IVeiculoRepository _repository;
    private readonly IMapper _mapper;

    public AtualizarVeiculoHandler(
        ILogger<AtualizarVeiculoHandler> logger,
        IVeiculoRepository repository,
        IMapper mapper)
    {
        _logger = logger;
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<VeiculoResponse>> Handle(
        AtualizarVeiculoCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando atualização de veículo. Id: {VeiculoId}", request.Id);

        try
        {
            var veiculoExistente = await _repository.ObterPorIdAsync(request.Id, cancellationToken);

            if (veiculoExistente is null)
            {
                _logger.LogWarning("Veículo não encontrado para atualização. Id: {VeiculoId}", request.Id);
                return Result<VeiculoResponse>.Falha(Erros.Veiculo.NaoEncontrado(request.Id));
            }

            _mapper.Map(request, veiculoExistente);

            var veiculoAtualizado = await _repository.AtualizarAsync(veiculoExistente, cancellationToken);

            var response = _mapper.Map<VeiculoResponse>(veiculoAtualizado);

            _logger.LogInformation("Veículo atualizado com sucesso. Id: {VeiculoId}", veiculoAtualizado.Id);

            return Result<VeiculoResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Falha ao atualizar veículo. Id={VeiculoId}",
                request.Id);

            return Result<VeiculoResponse>.Fail("Não foi possível atualizar o veículo. Tente novamente mais tarde.");
        }
    }
}
