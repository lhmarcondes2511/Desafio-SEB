using CreditCardVerifier.Application.Abstractions;
using CreditCardVerifier.Application.Contracts.Events;
using Microsoft.Extensions.Logging;

namespace CreditCardVerifier.Infrastructure.Messaging;

public sealed class NoOpCardEventsPublisher : ICardEventsPublisher
{
    private readonly ILogger<NoOpCardEventsPublisher> _logger;

    public NoOpCardEventsPublisher(ILogger<NoOpCardEventsPublisher> logger)
    {
        _logger = logger;
    }

    public Task PublishCardRegisteredAsync(CardRegisteredEvent @event, CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Card registered (RabbitMQ disabled): CardId={CardId}, FullName={FullName}, Brand={Brand}",
            @event.CardId,
            @event.FullName,
            @event.Brand);

        return Task.CompletedTask;
    }
}
