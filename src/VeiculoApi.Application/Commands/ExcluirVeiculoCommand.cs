using MediatR;
using VeiculoApi.Application.Common;

namespace VeiculoApi.Application.Commands;

public record ExcluirVeiculoCommand(Guid Id) : IRequest<Result<Unit>>;
