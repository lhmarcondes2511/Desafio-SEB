using CreditCardVerifier.Domain;

namespace CreditCardVerifier.Application.Cards.RegisterCard;

public sealed record RegisterCardResult(
    Guid Id,
    CreditCardBrand Brand,
    DateTimeOffset CreatedAt
);
