using CreditCardVerifier.Domain;

namespace CreditCardVerifier.Application.Contracts.Events;

public sealed record CardRegisteredEvent(
    Guid CardId,
    string FullName,
    CreditCardBrand Brand,
    DateTimeOffset RegisteredAt
);
