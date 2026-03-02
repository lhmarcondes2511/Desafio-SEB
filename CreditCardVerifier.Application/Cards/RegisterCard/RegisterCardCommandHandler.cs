using CreditCardVerifier.Application.Abstractions;
using CreditCardVerifier.Application.Contracts.Events;
using CreditCardVerifier.Domain;
using FluentValidation;
using MediatR;

namespace CreditCardVerifier.Application.Cards.RegisterCard;

public sealed class RegisterCardCommandHandler : IRequestHandler<RegisterCardCommand, RegisterCardResult>
{
    private readonly ICardRepository _repository;
    private readonly ICardEventsPublisher _eventsPublisher;

    public RegisterCardCommandHandler(ICardRepository repository, ICardEventsPublisher eventsPublisher)
    {
        _repository = repository;
        _eventsPublisher = eventsPublisher;
    }

    public async Task<RegisterCardResult> Handle(RegisterCardCommand request, CancellationToken cancellationToken)
    {
        var validation = CreditCardValidator.Validate(request.CardNumber);
        if (!validation.IsValid)
        {
            throw new ValidationException(validation.Error ?? "Invalid card.");
        }

        var now = DateTimeOffset.UtcNow;
        var entity = new CardRegistration
        {
            Id = Guid.NewGuid(),
            FullName = request.FullName.Trim(),
            BirthDate = request.BirthDate,
            CardNumber = validation.NormalizedCardNumber,
            Brand = validation.Brand,
            CreatedAt = now
        };

        await _repository.AddAsync(entity, cancellationToken);

        var @event = new CardRegisteredEvent(
            entity.Id,
            entity.FullName,
            entity.Brand,
            entity.CreatedAt
        );
        await _eventsPublisher.PublishCardRegisteredAsync(@event, cancellationToken);

        return new RegisterCardResult(entity.Id, entity.Brand, entity.CreatedAt);
    }
}
