using ExpenseTrackerAPI.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerAPI.Infrastructure.Configurations;

public class WalletConfiguration : IEntityTypeConfiguration<Wallet>
{
    public void Configure(EntityTypeBuilder<Wallet> builder)
    {
        builder.ToTable("Wallets");
        builder.HasKey(w => w.Id);

        builder.Property(w => w.Name).HasMaxLength(Wallet.NameMaxLength).IsRequired();
        builder.Property(w => w.CurrencyCode).HasMaxLength(3).IsFixedLength().IsRequired();
        builder.Property(w => w.OpeningBalance).HasPrecision(18, 2);
        builder.Property(w => w.Balance).HasPrecision(18, 2);

        // PostgreSQL's xmin system column as an optimistic concurrency token, so two
        // requests changing the same balance at once can't silently overwrite each other.
        builder.Property<uint>("xmin")
            .HasColumnType("xid")
            .ValueGeneratedOnAddOrUpdate()
            .IsConcurrencyToken();
    }
}
