using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using VeiculoApi.Domain.Entidades;
using VeiculoApi.Domain.Interfaces;
using VeiculoApi.Infra.Context;

namespace VeiculoApi.Infra.Repository;

public class VeiculoRepository : IVeiculoRepository
{
    private readonly VeiculoDbContext _context;
    private readonly ILogger<VeiculoRepository> _logger;

    public VeiculoRepository(VeiculoDbContext context, ILogger<VeiculoRepository> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Veiculo?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Buscando veículo por Id: {VeiculoId}", id);
        return await _context.Veiculos.FindAsync(new object[] { id }, cancellationToken);
    }

    public async Task<IEnumerable<Veiculo>> ObterTodosAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Buscando todos os veículos");
        return await _context.Veiculos.AsNoTracking().ToListAsync(cancellationToken);
    }

    public async Task<Veiculo> AdicionarAsync(Veiculo veiculo, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Adicionando veículo ao banco de dados. Id: {VeiculoId}", veiculo.Id);
        await _context.Veiculos.AddAsync(veiculo, cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogDebug("Veículo adicionado com sucesso. Id: {VeiculoId}", veiculo.Id);
        return veiculo;
    }

    public async Task<Veiculo> AtualizarAsync(Veiculo veiculo, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Atualizando veículo no banco de dados. Id: {VeiculoId}", veiculo.Id);
        _context.Veiculos.Update(veiculo);
        await _context.SaveChangesAsync(cancellationToken);
        _logger.LogDebug("Veículo atualizado com sucesso. Id: {VeiculoId}", veiculo.Id);
        return veiculo;
    }

    public async Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Excluindo veículo do banco de dados. Id: {VeiculoId}", id);
        var veiculo = await _context.Veiculos.FindAsync(new object[] { id }, cancellationToken);
        if (veiculo != null)
        {
            _context.Veiculos.Remove(veiculo);
            await _context.SaveChangesAsync(cancellationToken);
            _logger.LogDebug("Veículo excluído com sucesso. Id: {VeiculoId}", id);
        }
    }

    public async Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        _logger.LogDebug("Verificando existência do veículo. Id: {VeiculoId}", id);
        return await _context.Veiculos.AnyAsync(v => v.Id == id, cancellationToken);
    }
}
