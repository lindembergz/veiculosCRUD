using MediatR;
using VeiculoApi.Application.Common;
using VeiculoApi.Application.DTOs;
using VeiculoApi.Domain.Enumeradores;

namespace VeiculoApi.Application.Commands;

public record AtualizarVeiculoCommand(
    Guid Id,
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor) : IRequest<Result<VeiculoResponse>>;
