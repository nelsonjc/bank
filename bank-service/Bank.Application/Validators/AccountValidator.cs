using Bank.Application.DTOs;
using FluentValidation;

namespace Bank.Application.Validators
{
    public class CreateAccountValidator : AbstractValidator<CreateAccountDto>
    {
        public CreateAccountValidator()
        {
            RuleFor(x => x.Number)
                .NotEmpty().WithMessage("El número de cuenta es obligatorio")
                .Length(6, 20).WithMessage("El número de cuenta debe tener entre 6 y 20 caracteres");

            RuleFor(x => x.AccountType)
                .IsInEnum().WithMessage("Tipo de cuenta inválido");

            RuleFor(x => x.OpeningBalance)
                .GreaterThanOrEqualTo(0).WithMessage("El saldo de apertura no puede ser negativo");
        }
    }

    public class UpdateAccountValidator : AbstractValidator<UpdateAccountDto>
    {
        public UpdateAccountValidator()
        {
            RuleFor(x => x.Number)
                .NotEmpty().WithMessage("El número de cuenta es obligatorio");

            RuleFor(x => x.OpeningBalance)
                .GreaterThanOrEqualTo(0).WithMessage("El saldo de apertura no puede ser negativo");
        }
    }
}
