using VeiculoApi.Domain.Enumeradores;

namespace VeiculoApi.Application.DTOs;

public record AtualizarVeiculoRequest(
    string Descricao,
    Marca Marca,
    string Modelo,
    string? Opcionais,
    decimal? Valor);
