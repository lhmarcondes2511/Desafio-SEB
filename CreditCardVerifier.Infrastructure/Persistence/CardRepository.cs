using CreditCardVerifier.Application.Abstractions;
using CreditCardVerifier.Domain;

namespace CreditCardVerifier.Infrastructure.Persistence;

public sealed class CardRepository : ICardRepository
{
    private readonly CardsDbContext _db;

    public CardRepository(CardsDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(CardRegistration card, CancellationToken cancellationToken)
    {
        _db.Cards.Add(card);
        await _db.SaveChangesAsync(cancellationToken);
    }
}
