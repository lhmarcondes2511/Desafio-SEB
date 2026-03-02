using CreditCardVerifier.Application.Contracts.Events;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace CreditCardVerifier.Infrastructure.Messaging;

public sealed class CardRegisteredConsumer : IConsumer<CardRegisteredEvent>
{
    private readonly ILogger<CardRegisteredConsumer> _logger;

    public CardRegisteredConsumer(ILogger<CardRegisteredConsumer> logger)
    {
        _logger = logger;
    }

    public Task Consume(ConsumeContext<CardRegisteredEvent> context)
    {
        var @event = context.Message;
        
        _logger.LogInformation(
            "Card registered event received: CardId={CardId}, FullName={FullName}, Brand={Brand}, RegisteredAt={RegisteredAt}",
            @event.CardId,
            @event.FullName,
            @event.Brand,
            @event.RegisteredAt);

        return Task.CompletedTask;
    }
}
