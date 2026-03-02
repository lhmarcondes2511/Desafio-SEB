using CreditCardVerifier.Application.Contracts.Events;

namespace CreditCardVerifier.Application.Abstractions;

public interface ICardEventsPublisher
{
    Task PublishCardRegisteredAsync(CardRegisteredEvent @event, CancellationToken cancellationToken);
}
