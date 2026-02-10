using FluentValidation;
using LivrariaCentral.Application.DTOs;

namespace LivrariaCentral.Application.Validators;

public class LivroCreateValidator : AbstractValidator<LivroCreateDTO>
{
    public LivroCreateValidator()
    {
        RuleFor(x => x.Titulo)
            .NotEmpty().WithMessage("O título é obrigatório.")
            .Length(3, 100).WithMessage("O título deve ter entre 3 e 100 caracteres.");

        RuleFor(x => x.Autor)
            .NotEmpty().WithMessage("O autor é obrigatório.");

        RuleFor(x => x.Preco)
            .GreaterThan(0).WithMessage("O preço deve ser maior que zero.");

        RuleFor(x => x.Estoque)
            .GreaterThanOrEqualTo(0).WithMessage("O estoque não pode ser negativo.");
    }
}