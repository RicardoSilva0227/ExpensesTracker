using System.Text.RegularExpressions;

namespace ExpenseTrackerAPI.Domain;

public partial class Transaction
{
    public const int TitleMaxLength = 200;
    public const int NotesMaxLength = 1000;
    public const int NifLength = 9;

    private Transaction() { } // EF Core

    public Transaction(
        string title,
        decimal amount,
        TransactionType type,
        DateTime date,
        int walletId,
        int categoryId,
        string? nif = null,
        string? notes = null)
    {
        Set(title, amount, type, date, walletId, categoryId, nif, notes);
        CreatedAt = DateTime.UtcNow;
    }

    public int Id { get; private set; }
    public string Title { get; private set; } = string.Empty;

    /// <summary>Always positive; <see cref="Type"/> says whether it adds or subtracts.</summary>
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }

    /// <summary>Always stored in UTC.</summary>
    public DateTime Date { get; private set; }
    public string? Nif { get; private set; }
    public string? Notes { get; private set; }
    public int WalletId { get; private set; }
    public int CategoryId { get; private set; }
    public DateTime CreatedAt { get; private set; }

    /// <summary>The effect this transaction has on its wallet's balance.</summary>
    public decimal SignedAmount => Type == TransactionType.Income ? Amount : -Amount;

    /// <summary>
    /// Replaces every editable value. The caller must revert this transaction on its
    /// current wallet before calling this, and apply it on the (possibly new) wallet after.
    /// </summary>
    public void Update(
        string title,
        decimal amount,
        TransactionType type,
        DateTime date,
        int walletId,
        int categoryId,
        string? nif,
        string? notes)
        => Set(title, amount, type, date, walletId, categoryId, nif, notes);

    private void Set(
        string title,
        decimal amount,
        TransactionType type,
        DateTime date,
        int walletId,
        int categoryId,
        string? nif,
        string? notes)
    {
        if (string.IsNullOrWhiteSpace(title))
            throw new DomainException("Title is required.");
        if (title.Trim().Length > TitleMaxLength)
            throw new DomainException($"Title must be at most {TitleMaxLength} characters.");
        if (amount <= 0)
            throw new DomainException("Amount must be greater than zero.");
        if (decimal.Round(amount, 2) != amount)
            throw new DomainException("Amount can have at most two decimal places.");
        if (!Enum.IsDefined(type))
            throw new DomainException("Unknown transaction type.");

        nif = string.IsNullOrWhiteSpace(nif) ? null : nif.Trim();
        if (nif is not null && !NifPattern().IsMatch(nif))
            throw new DomainException($"NIF must be exactly {NifLength} digits.");

        notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
        if (notes is not null && notes.Length > NotesMaxLength)
            throw new DomainException($"Notes must be at most {NotesMaxLength} characters.");

        Title = title.Trim();
        Amount = amount;
        Type = type;
        Date = ToUtc(date);
        WalletId = walletId;
        CategoryId = categoryId;
        Nif = nif;
        Notes = notes;
    }

    private static DateTime ToUtc(DateTime value) => value.Kind switch
    {
        DateTimeKind.Utc => value,
        DateTimeKind.Local => value.ToUniversalTime(),
        _ => DateTime.SpecifyKind(value, DateTimeKind.Utc),
    };

    [GeneratedRegex(@"^\d{9}$")]
    private static partial Regex NifPattern();
}
