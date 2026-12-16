using ExpenseTrackerAPI.Domain;

namespace ExpenseTracker.Tests.Domain;

public class WalletTests
{
    // A new wallet has Id 0 until it is saved, so test transactions use WalletId 0 too.
    private static Transaction Tx(decimal amount, TransactionType type, int walletId = 0) =>
        new("Test", amount, type, new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Utc), walletId, categoryId: 1);

    [Fact]
    public void New_wallet_starts_at_opening_balance()
    {
        var wallet = new Wallet("Main", "eur", 100m);

        Assert.Equal(100m, wallet.Balance);
        Assert.Equal(100m, wallet.OpeningBalance);
        Assert.Equal("EUR", wallet.CurrencyCode);
    }

    [Fact]
    public void Apply_income_adds_to_balance()
    {
        var wallet = new Wallet("Main", "EUR", 100m);
        wallet.Apply(Tx(50m, TransactionType.Income));
        Assert.Equal(150m, wallet.Balance);
    }

    [Fact]
    public void Apply_expense_subtracts_from_balance()
    {
        var wallet = new Wallet("Main", "EUR", 100m);
        wallet.Apply(Tx(30m, TransactionType.Expense));
        Assert.Equal(70m, wallet.Balance);
    }

    [Theory]
    [InlineData(TransactionType.Income)]
    [InlineData(TransactionType.Expense)]
    public void Revert_undoes_apply(TransactionType type)
    {
        var wallet = new Wallet("Main", "EUR", 100m);
        var tx = Tx(42.5m, type);

        wallet.Apply(tx);
        wallet.Revert(tx);

        Assert.Equal(100m, wallet.Balance);
    }

    [Fact]
    public void Revert_then_apply_after_update_moves_balance_correctly()
    {
        var wallet = new Wallet("Main", "EUR", 100m);
        var tx = Tx(30m, TransactionType.Expense);
        wallet.Apply(tx);

        wallet.Revert(tx);
        tx.Update("Test", 40m, TransactionType.Expense, tx.Date, 0, 1, null, null);
        wallet.Apply(tx);

        Assert.Equal(60m, wallet.Balance);
    }

    [Fact]
    public void Apply_rejects_transaction_from_another_wallet()
    {
        var wallet = new Wallet("Main", "EUR", 0m);
        Assert.Throws<DomainException>(() => wallet.Apply(Tx(10m, TransactionType.Income, walletId: 99)));
        Assert.Equal(0m, wallet.Balance);
    }

    [Theory]
    [InlineData("", "EUR")]
    [InlineData("   ", "EUR")]
    [InlineData("Main", "EU")]
    [InlineData("Main", "EURO")]
    [InlineData("Main", "E1R")]
    public void Invalid_name_or_currency_is_rejected(string name, string currency)
    {
        Assert.Throws<DomainException>(() => new Wallet(name, currency, 0m));
    }

    [Fact]
    public void Update_changes_name_and_currency_but_not_balance()
    {
        var wallet = new Wallet("Main", "EUR", 100m);
        wallet.Update("Savings", "USD");

        Assert.Equal("Savings", wallet.Name);
        Assert.Equal("USD", wallet.CurrencyCode);
        Assert.Equal(100m, wallet.Balance);
    }
}
