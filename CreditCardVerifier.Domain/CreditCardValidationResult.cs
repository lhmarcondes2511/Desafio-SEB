namespace CreditCardVerifier.Domain;

public sealed record CreditCardValidationResult(
    bool IsValid,
    CreditCardBrand Brand,
    string NormalizedCardNumber,
    string? Error
);
