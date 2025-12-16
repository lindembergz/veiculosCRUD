using MediatR;
using VeiculoApi.Application.Common;
using VeiculoApi.Application.DTOs;

namespace VeiculoApi.Application.Queries;

public record ListarVeiculosQuery() : IRequest<Result<IEnumerable<VeiculoResponse>>>;
