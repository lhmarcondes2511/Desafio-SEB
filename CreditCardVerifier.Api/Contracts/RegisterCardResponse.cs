namespace CreditCardVerifier.Api.Contracts;

public sealed record RegisterCardResponse(
    Guid Id,
    string Brand,
    DateTimeOffset CreatedAt
);
