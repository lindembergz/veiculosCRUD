using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using VeiculoApi.Application.Common;
using VeiculoApi.Application.DTOs;
using VeiculoApi.Application.Queries;
using VeiculoApi.Domain.Interfaces;

namespace VeiculoApi.Application.Handlers;

public sealed class ListarVeiculosHandler : IRequestHandler<ListarVeiculosQuery, Result<IEnumerable<VeiculoResponse>>>
{
    private readonly ILogger<ListarVeiculosHandler> _logger;
    private readonly IVeiculoRepository _repository;
    private readonly IMapper _mapper;

    public ListarVeiculosHandler(
        ILogger<ListarVeiculosHandler> logger,
        IVeiculoRepository repository,
        IMapper mapper)
    {
        _logger = logger;
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<Result<IEnumerable<VeiculoResponse>>> Handle(
        ListarVeiculosQuery request,
        CancellationToken cancellationToken)
    {
        _logger.LogDebug("Listando todos os veículos");

        try
        {
            var veiculos = await _repository.ObterTodosAsync(cancellationToken);

            var response = _mapper.Map<IEnumerable<VeiculoResponse>>(veiculos);

            var count = response.Count();
            _logger.LogInformation("Listagem concluída. Total de veículos: {Count}", count);

            return Result<IEnumerable<VeiculoResponse>>.Ok(response);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Falha ao listar veículos");

            return Result<IEnumerable<VeiculoResponse>>.Fail("Não foi possível listar os veículos. Tente novamente mais tarde.");
        }
    }
}
