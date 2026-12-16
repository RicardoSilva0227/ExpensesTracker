using ExpenseTrackerAPI.Domain;

namespace ExpenseTracker.Tests.Domain;

public class TransactionTests
{
    private static readonly DateTime Day = new(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Transaction Create(
        string title = "Groceries",
        decimal amount = 10m,
        TransactionType type = TransactionType.Expense,
        DateTime? date = null,
        string? nif = null,
        string? notes = null) =>
        new(title, amount, type, date ?? Day, walletId: 1, categoryId: 1, nif, notes);

    [Fact]
    public void Valid_transaction_is_created()
    {
        var tx = Create(title: "  Lidl  ", nif: "123456789", notes: " weekly ");

        Assert.Equal("Lidl", tx.Title);
        Assert.Equal("123456789", tx.Nif);
        Assert.Equal("weekly", tx.Notes);
        Assert.Equal(-10m, tx.SignedAmount);
    }

    [Fact]
    public void Income_has_positive_signed_amount()
    {
        Assert.Equal(10m, Create(type: TransactionType.Income).SignedAmount);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(0.001)]
    public void Amount_must_be_positive_with_at_most_two_decimals(double amount)
    {
        Assert.Throws<DomainException>(() => Create(amount: (decimal)amount));
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Title_is_required(string title)
    {
        Assert.Throws<DomainException>(() => Create(title: title));
    }

    [Fact]
    public void Title_too_long_is_rejected()
    {
        Assert.Throws<DomainException>(() => Create(title: new string('a', Transaction.TitleMaxLength + 1)));
    }

    [Theory]
    [InlineData("12345678")]
    [InlineData("1234567890")]
    [InlineData("12345678a")]
    [InlineData("123 456 789")]
    public void Nif_must_be_nine_digits(string nif)
    {
        Assert.Throws<DomainException>(() => Create(nif: nif));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Empty_nif_is_stored_as_null(string? nif)
    {
        Assert.Null(Create(nif: nif).Nif);
    }

    [Fact]
    public void Unknown_type_is_rejected()
    {
        Assert.Throws<DomainException>(() => Create(type: (TransactionType)7));
    }

    [Fact]
    public void Unspecified_date_is_treated_as_utc()
    {
        var tx = Create(date: new DateTime(2026, 12, 1, 10, 0, 0, DateTimeKind.Unspecified));

        Assert.Equal(DateTimeKind.Utc, tx.Date.Kind);
        Assert.Equal(10, tx.Date.Hour);
    }

    [Fact]
    public void Failed_update_leaves_values_unchanged()
    {
        var tx = Create(amount: 10m);

        Assert.Throws<DomainException>(() => tx.Update("Groceries", -5m, TransactionType.Expense, Day, 1, 1, null, null));
        Assert.Equal(10m, tx.Amount);
    }
}
