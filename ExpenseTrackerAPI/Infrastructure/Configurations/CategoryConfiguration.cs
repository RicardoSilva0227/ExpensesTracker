using ExpenseTrackerAPI.Domain;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerAPI.Infrastructure.Configurations;

public class CategoryConfiguration : IEntityTypeConfiguration<Category>
{
    public void Configure(EntityTypeBuilder<Category> builder)
    {
        builder.ToTable("Categories");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name).HasMaxLength(Category.NameMaxLength).IsRequired();
        builder.HasIndex(c => c.Name).IsUnique();
        builder.Property(c => c.Icon).HasMaxLength(Category.IconMaxLength);
        builder.Property(c => c.Color).HasMaxLength(Category.ColorMaxLength);
        builder.Property(c => c.Kind).HasConversion<int>();

        builder.HasData(
            new { Id = 1, Name = "Groceries", Kind = CategoryKind.Expense },
            new { Id = 2, Name = "Rent", Kind = CategoryKind.Expense },
            new { Id = 3, Name = "Internet", Kind = CategoryKind.Expense },
            new { Id = 4, Name = "Water", Kind = CategoryKind.Expense },
            new { Id = 5, Name = "Energy", Kind = CategoryKind.Expense },
            new { Id = 6, Name = "Transport", Kind = CategoryKind.Expense },
            new { Id = 7, Name = "Health", Kind = CategoryKind.Expense },
            new { Id = 8, Name = "Restaurants", Kind = CategoryKind.Expense },
            new { Id = 9, Name = "Subscriptions", Kind = CategoryKind.Expense },
            new { Id = 10, Name = "Other", Kind = CategoryKind.Expense },
            new { Id = 11, Name = "Salary", Kind = CategoryKind.Income },
            new { Id = 12, Name = "Other income", Kind = CategoryKind.Income });
    }
}
