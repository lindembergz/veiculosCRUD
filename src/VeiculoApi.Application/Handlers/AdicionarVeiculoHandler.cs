using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using VeiculoApi.Application.Commands;
using VeiculoApi.Application.Common;
using VeiculoApi.Application.DTOs;
using VeiculoApi.Domain.Entidades;
using VeiculoApi.Domain.Interfaces;

namespace VeiculoApi.Application.Handlers;

public sealed class AdicionarVeiculoHandler : IRequestHandler<AdicionarVeiculoCommand, Result<VeiculoResponse>>
{
    private readonly ILogger<AdicionarVeiculoHandler> _logger;
    private readonly IVeiculoRepository _repository;
    private readonly IMapper _mapper;

    public AdicionarVeiculoHandler(
        ILogger<AdicionarVeiculoHandler> logger,
        IVeiculoRepository repository,
        IMapper mapper)
    {
        _logger = logger;
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<VeiculoResponse>> Handle(
        AdicionarVeiculoCommand request,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation("Iniciando criação de veículo {@Request}", request);

        try
        {
            var veiculo = _mapper.Map<Veiculo>(request);
            veiculo.Id = Guid.NewGuid();

            var veiculoCriado = await _repository.AdicionarAsync(veiculo, cancellationToken);

            var response = _mapper.Map<VeiculoResponse>(veiculoCriado);

            _logger.LogInformation("Veículo criado com sucesso. Id: {VeiculoId}", veiculoCriado.Id);

            return Result<VeiculoResponse>.Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex,
                "Falha ao criar veículo. Marca={Marca} Modelo={Modelo}",
                request.Marca, request.Modelo);

            return Result<VeiculoResponse>.Fail("Não foi possível cadastrar o veículo. Tente novamente mais tarde.");
        }
    }
}
