using CreditCardVerifier.Application.Contracts.Events;
using CreditCardVerifier.Domain;
using CreditCardVerifier.Infrastructure.Persistence;
using MassTransit;
using Microsoft.Extensions.Logging;

namespace CreditCardVerifier.Infrastructure.Messaging;

public sealed class CardRegisteredConsumer : IConsumer<CardRegisteredEvent>
{
    private readonly CardsDbContext _context;
    private readonly ILogger<CardRegisteredConsumer> _logger;

    public CardRegisteredConsumer(CardsDbContext context, ILogger<CardRegisteredConsumer> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task Consume(ConsumeContext<CardRegisteredEvent> context)
    {
        var @event = context.Message;

        var entity = new CardRegistrationAudit
        {
            Id = Guid.NewGuid(),
            CardId = @event.CardId,
            FullName = @event.FullName,
            Brand = @event.Brand,
            RegisteredAt = @event.RegisteredAt
        };

        _context.CardRegistrationAudits.Add(entity);
        await _context.SaveChangesAsync();

        _logger.LogInformation(
            "Card registered event received: CardId={CardId}, FullName={FullName}, Brand={Brand}, RegisteredAt={RegisteredAt}",
            @event.CardId,
            @event.FullName,
            @event.Brand,
            @event.RegisteredAt);
    }
}
