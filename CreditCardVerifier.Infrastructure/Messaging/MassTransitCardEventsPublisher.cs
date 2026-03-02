using CreditCardVerifier.Application.Abstractions;
using CreditCardVerifier.Application.Contracts.Events;
using MassTransit;

namespace CreditCardVerifier.Infrastructure.Messaging;

public sealed class MassTransitCardEventsPublisher : ICardEventsPublisher
{
    private readonly IPublishEndpoint _publishEndpoint;

    public MassTransitCardEventsPublisher(IPublishEndpoint publishEndpoint)
    {
        _publishEndpoint = publishEndpoint;
    }

    public async Task PublishCardRegisteredAsync(CardRegisteredEvent @event, CancellationToken cancellationToken)
    {
        await _publishEndpoint.Publish(@event, cancellationToken);
    }
}
