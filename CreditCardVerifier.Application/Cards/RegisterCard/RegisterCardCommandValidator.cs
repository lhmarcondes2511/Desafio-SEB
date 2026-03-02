using FluentValidation;

namespace CreditCardVerifier.Application.Cards.RegisterCard;

public sealed class RegisterCardCommandValidator : AbstractValidator<RegisterCardCommand>
{
    public RegisterCardCommandValidator()
    {
        RuleFor(x => x.FullName)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.CardNumber)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.BirthDate)
            .NotEmpty();
    }
}
