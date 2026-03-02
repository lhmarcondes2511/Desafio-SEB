using CreditCardVerifier.Domain;

namespace CreditCardVerifier.Application.Abstractions;

public interface ICardRepository
{
    Task AddAsync(CardRegistration card, CancellationToken cancellationToken);
}
