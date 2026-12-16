using ExpenseTrackerAPI.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerAPI.Infrastructure.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions", t => t.HasCheckConstraint("CK_Transactions_Amount_Positive", "\"Amount\" > 0"));
        builder.HasKey(t => t.Id);

        builder.Property(t => t.Title).HasMaxLength(Transaction.TitleMaxLength).IsRequired();
        builder.Property(t => t.Amount).HasPrecision(18, 2);
        builder.Property(t => t.Type).HasConversion<int>();
        builder.Property(t => t.Nif).HasMaxLength(Transaction.NifLength).IsFixedLength();
        builder.Property(t => t.Notes).HasMaxLength(Transaction.NotesMaxLength);
        builder.Ignore(t => t.SignedAmount);

        builder.HasOne<Wallet>().WithMany().HasForeignKey(t => t.WalletId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne<Category>().WithMany().HasForeignKey(t => t.CategoryId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.WalletId, t.Date });
        builder.HasIndex(t => t.Date);
    }
}
