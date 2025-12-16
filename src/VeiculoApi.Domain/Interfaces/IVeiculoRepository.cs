using VeiculoApi.Domain.Entidades;

namespace VeiculoApi.Domain.Interfaces;

public interface IVeiculoRepository
{
    Task<Veiculo?> ObterPorIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<IEnumerable<Veiculo>> ObterTodosAsync(CancellationToken cancellationToken = default);
    Task<Veiculo> AdicionarAsync(Veiculo veiculo, CancellationToken cancellationToken = default);
    Task<Veiculo> AtualizarAsync(Veiculo veiculo, CancellationToken cancellationToken = default);
    Task ExcluirAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> ExisteAsync(Guid id, CancellationToken cancellationToken = default);
}
