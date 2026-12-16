using System.Text.RegularExpressions;

namespace ExpenseTrackerAPI.Domain;

public partial class Wallet
{
    public const int NameMaxLength = 100;

    private Wallet() { } // EF Core

    public Wallet(string name, string currencyCode, decimal openingBalance)
    {
        SetDetails(name, currencyCode);
        if (decimal.Round(openingBalance, 2) != openingBalance)
            throw new DomainException("Opening balance can have at most two decimal places.");

        OpeningBalance = openingBalance;
        Balance = openingBalance;
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Name { get; private set; } = string.Empty;

    /// <summary>ISO 4217 code, e.g. EUR.</summary>
    public string CurrencyCode { get; private set; } = string.Empty;
    public decimal OpeningBalance { get; private set; }

    /// <summary>Only changes through <see cref="Apply"/> and <see cref="Revert"/>.</summary>
    public decimal Balance { get; private set; }
    public DateTime CreatedAt { get; private set; }

    public void Update(string name, string currencyCode) => SetDetails(name, currencyCode);

    /// <summary>Adds the transaction's effect to the balance.</summary>
    public void Apply(Transaction transaction)
    {
        EnsureBelongsHere(transaction);
        Balance += transaction.SignedAmount;
    }

    /// <summary>Removes the transaction's effect from the balance.</summary>
    public void Revert(Transaction transaction)
    {
        EnsureBelongsHere(transaction);
        Balance -= transaction.SignedAmount;
    }

    private void EnsureBelongsHere(Transaction transaction)
    {
        ArgumentNullException.ThrowIfNull(transaction);
        if (transaction.WalletId != Id)
            throw new DomainException("The transaction belongs to a different wallet.");
    }

    private void SetDetails(string name, string currencyCode)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainException("Wallet name is required.");
        if (name.Trim().Length > NameMaxLength)
            throw new DomainException($"Wallet name must be at most {NameMaxLength} characters.");

        currencyCode = (currencyCode ?? string.Empty).Trim().ToUpperInvariant();
        if (!CurrencyCodePattern().IsMatch(currencyCode))
            throw new DomainException("Currency code must be a 3-letter ISO code, e.g. EUR.");

        Name = name.Trim();
        CurrencyCode = currencyCode;
    }

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex CurrencyCodePattern();
}
