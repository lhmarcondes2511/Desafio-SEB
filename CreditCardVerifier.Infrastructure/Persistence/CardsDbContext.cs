using CreditCardVerifier.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage.ValueConversion;

namespace CreditCardVerifier.Infrastructure.Persistence;

public sealed class CardsDbContext : DbContext
{
    public CardsDbContext(DbContextOptions<CardsDbContext> options) : base(options)
    {
    }

    public DbSet<CardRegistration> Cards => Set<CardRegistration>();
    public DbSet<CardRegistrationAudit> CardRegistrationAudits => Set<CardRegistrationAudit>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var birthDateConverter = new ValueConverter<DateOnly, DateTime>(
            d => d.ToDateTime(TimeOnly.MinValue),
            d => DateOnly.FromDateTime(d));

        modelBuilder.Entity<CardRegistration>(entity =>
        {
            entity.ToTable("Cards");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.FullName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.CardNumber)
                .HasMaxLength(19)
                .IsRequired();

            entity.Property(x => x.Brand)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(x => x.BirthDate)
                .HasConversion(birthDateConverter)
                .HasColumnType("date")
                .IsRequired();

            entity.Property(x => x.CreatedAt)
                .IsRequired();
        });

        modelBuilder.Entity<CardRegistrationAudit>(entity =>
        {
            entity.ToTable("CardRegistrationAudits");
            entity.HasKey(x => x.Id);

            entity.Property(x => x.CardId)
                .IsRequired();

            entity.Property(x => x.FullName)
                .HasMaxLength(200)
                .IsRequired();

            entity.Property(x => x.Brand)
                .HasConversion<int>()
                .IsRequired();

            entity.Property(x => x.RegisteredAt)
                .IsRequired();
        });

        base.OnModelCreating(modelBuilder);
    }
}
