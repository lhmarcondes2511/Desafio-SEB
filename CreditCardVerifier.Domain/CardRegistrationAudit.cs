namespace CreditCardVerifier.Domain
{
    public class CardRegistrationAudit
    {
        public Guid Id { get; set; }
        public Guid CardId { get; set; }
        public string FullName { get; set; } = default!;
        public CreditCardBrand Brand { get; set; }
        public DateTimeOffset RegisteredAt { get; set; }
    }
}
