using ExpenseTrackerAPI.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace ExpenseTrackerAPI.Infrastructure.Configurations;

public class CurrencyConfiguration : IEntityTypeConfiguration<Currency>
{
    private static readonly DateTime SeedDate = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    public void Configure(EntityTypeBuilder<Currency> builder)
    {
        builder.HasData(
            new Currency
            {
                Id = 1,
                Name = "Euro",
                Acronym = "EUR",
                Symbol = "€",
                DecimalPlaces = 2,
                CultureCode = "pt-PT",
                IsDefault = true,
                IsCrypto = false,
                Country = "European Union",
                DateOfCreation = SeedDate,
            },
            new Currency
            {
                Id = 2,
                Name = "US Dollar",
                Acronym = "USD",
                Symbol = "$",
                DecimalPlaces = 2,
                CultureCode = "en-US",
                IsDefault = false,
                IsCrypto = false,
                Country = "United States",
                DateOfCreation = SeedDate,
            },
            new Currency
            {
                Id = 3,
                Name = "Japanese Yen",
                Acronym = "JPY",
                Symbol = "¥",
                DecimalPlaces = 0,
                CultureCode = "ja-JP",
                IsDefault = false,
                IsCrypto = false,
                Country = "Japan",
                DateOfCreation = SeedDate,
            });
    }
}
