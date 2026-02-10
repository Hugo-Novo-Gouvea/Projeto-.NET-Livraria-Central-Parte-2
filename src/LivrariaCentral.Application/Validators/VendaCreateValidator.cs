using FluentValidation;
using LivrariaCentral.Application.DTOs;

namespace LivrariaCentral.Application.Validators;

public class VendaCreateValidator : AbstractValidator<VendaCreateDTO>
{
    public VendaCreateValidator()
    {
        RuleFor(x => x.LivroId)
            .GreaterThan(0).WithMessage("Informe um ID de livro válido.");

        RuleFor(x => x.Quantidade)
            .GreaterThan(0).WithMessage("A quantidade deve ser pelo menos 1.")
            .LessThan(100).WithMessage("Você só pode comprar até 100 livros por vez.");
    }
}