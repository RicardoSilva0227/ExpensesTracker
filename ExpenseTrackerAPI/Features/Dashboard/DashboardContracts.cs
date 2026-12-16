namespace ExpenseTrackerAPI.Features.Dashboard;

public sealed record DashboardWallet(int Id, string Name, string CurrencyCode, decimal Balance);

public sealed record CategoryTotal(int Id, string Name, string? Color, decimal Total);

public sealed record DashboardSummary(
    DateTime? From,
    DateTime? To,
    IReadOnlyList<DashboardWallet> Wallets,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal Net,
    IReadOnlyList<CategoryTotal> ExpensesByCategory,
    IReadOnlyList<Transactions.TransactionResponse> LatestTransactions);
