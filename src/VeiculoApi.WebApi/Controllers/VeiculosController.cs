using MediatR;
using Microsoft.AspNetCore.Mvc;
using VeiculoApi.Application.Commands;
using VeiculoApi.Application.DTOs;
using VeiculoApi.Application.Queries;

namespace VeiculoApi.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class VeiculosController : ControllerBase
{
    private readonly IMediator _mediator;

    public VeiculosController(IMediator mediator)
    {
        _mediator = mediator;
    }

    [HttpPost]
    [ProducesResponseType(typeof(VeiculoResponse), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<IActionResult> Criar([FromBody] CriarVeiculoRequest request)
    {
        var command = new AdicionarVeiculoCommand(
            request.Descricao,
            request.Marca,
            request.Modelo,
            request.Opcionais,
            request.Valor);

        var resultado = await _mediator.Send(command);

        return resultado.Sucesso
            ? CreatedAtAction(nameof(ObterPorId), new { id = resultado.Valor!.Id }, resultado.Valor)
            : BadRequest(resultado.Erro);
    }

    [HttpPut("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Atualizar(Guid id, [FromBody] AtualizarVeiculoRequest request)
    {
        var command = new AtualizarVeiculoCommand(
            id,
            request.Descricao,
            request.Marca,
            request.Modelo,
            request.Opcionais,
            request.Valor);

        var resultado = await _mediator.Send(command);

        if (!resultado.Sucesso)
        {
            return resultado.Erro!.Codigo == "Veiculo.NaoEncontrado"
                ? NotFound(resultado.Erro)
                : BadRequest(resultado.Erro);
        }

        return Ok(resultado.Valor);
    }

    [HttpGet("{id:guid}")]
    [ProducesResponseType(typeof(VeiculoResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> ObterPorId(Guid id)
    {
        var resultado = await _mediator.Send(new ObterVeiculoPorIdQuery(id));

        return resultado.Sucesso
            ? Ok(resultado.Valor)
            : NotFound(resultado.Erro);
    }

    [HttpGet]
    [ProducesResponseType(typeof(IEnumerable<VeiculoResponse>), StatusCodes.Status200OK)]
    public async Task<IActionResult> Listar()
    {
        var resultado = await _mediator.Send(new ListarVeiculosQuery());

        return Ok(resultado.Valor);
    }

    [HttpDelete("{id:guid}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Excluir(Guid id)
    {
        var resultado = await _mediator.Send(new ExcluirVeiculoCommand(id));

        return resultado.Sucesso
            ? NoContent()
            : NotFound(resultado.Erro);
    }
}
