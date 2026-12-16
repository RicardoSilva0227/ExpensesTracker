namespace ExpenseTrackerAPI.Domain;

/// <summary>Read-only reference data, seeded with the database.</summary>
public class Currency
{
    public int Id { get; set; }
    public required string Name { get; set; }        // e.g. "US Dollar"
    public required string Acronym { get; set; }     // ISO code, e.g. "USD"
    public required string Symbol { get; set; }      // e.g. "$"
    public int DecimalPlaces { get; set; }
    public required string CultureCode { get; set; } // e.g. "en-US"
    public decimal? ExchangeRateToBase { get; set; }
    public bool IsDefault { get; set; }
    public bool IsCrypto { get; set; }
    public string? Country { get; set; }
    public DateTime DateOfCreation { get; set; }
    public DateTime? LastUpdated { get; set; }
}
