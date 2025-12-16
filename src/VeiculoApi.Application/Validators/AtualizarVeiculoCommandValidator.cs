using FluentValidation;
using VeiculoApi.Application.Commands;
using VeiculoApi.Domain.Enumeradores;

namespace VeiculoApi.Application.Validators;

public class AtualizarVeiculoCommandValidator : AbstractValidator<AtualizarVeiculoCommand>
{
    public AtualizarVeiculoCommandValidator()
    {
        RuleFor(x => x.Id)
            .NotEmpty()
            .WithMessage("Id é obrigatório.");

        RuleFor(x => x.Descricao)
            .NotEmpty()
            .WithMessage("Descrição é obrigatória.");

        RuleFor(x => x.Marca)
            .IsInEnum()
            .WithMessage("Marca deve ser um valor válido.");

        RuleFor(x => x.Modelo)
            .NotEmpty()
            .WithMessage("Modelo é obrigatório.");
    }
}
