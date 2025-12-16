using VeiculoApi.Domain.Enumeradores;

namespace VeiculoApi.Application.DTOs;

public record VeiculoResponse(
    Guid Id,
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor);
