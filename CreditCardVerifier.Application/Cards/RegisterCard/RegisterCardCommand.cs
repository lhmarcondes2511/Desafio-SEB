using MediatR;

namespace CreditCardVerifier.Application.Cards.RegisterCard;

public sealed record RegisterCardCommand(
    string CardNumber,
    string FullName,
    DateOnly BirthDate
) : IRequest<RegisterCardResult>;
