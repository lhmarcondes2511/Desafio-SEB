namespace CreditCardVerifier.Domain;

public class CardRegistration
{
    public Guid Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public DateOnly BirthDate { get; set; }
    public string CardNumber { get; set; } = string.Empty;
    public CreditCardBrand Brand { get; set; }
    public DateTimeOffset CreatedAt { get; set; }
}
