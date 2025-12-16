using MediatR;
using VeiculoApi.Application.Common;
using VeiculoApi.Application.DTOs;

namespace VeiculoApi.Application.Queries;

public record ObterVeiculoPorIdQuery(Guid Id) : IRequest<Result<VeiculoResponse>>;
