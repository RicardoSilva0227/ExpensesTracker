using ExpenseTrackerAPI.Common;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Features.Transactions;

/// <summary>
/// Use cases for transactions. Every change to a transaction and to the wallet
/// balance it affects is saved in one SaveChangesAsync call.
/// </summary>
public sealed class TransactionHandlers(AppDbContext db)
{
    public async Task<PagedResult<TransactionResponse>> ListAsync(TransactionQuery query, CancellationToken ct)
    {
        var transactions = db.Transactions.AsNoTracking();

        if (query.From is { } from)
        {
            var start = from.AsUtc().Date;
            transactions = transactions.Where(t => t.Date >= start);
        }
        if (query.To is { } to)
        {
            var endExclusive = to.AsUtc().Date.AddDays(1);
            transactions = transactions.Where(t => t.Date < endExclusive);
        }
        if (query.WalletId is { } walletId)
            transactions = transactions.Where(t => t.WalletId == walletId);
        if (query.CategoryId is { } categoryId)
            transactions = transactions.Where(t => t.CategoryId == categoryId);
        if (query.Type is { } type)
            transactions = transactions.Where(t => t.Type == type);

        var total = await transactions.CountAsync(ct);
        var items = await transactions
            .OrderByDescending(t => t.Date)
            .ThenByDescending(t => t.Id)
            .Skip((query.Page - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(ct);

        return new PagedResult<TransactionResponse>(
            items.Select(t => t.ToDto()).ToList(), query.Page, query.PageSize, total);
    }

    public async Task<TransactionResponse> GetAsync(int id, CancellationToken ct)
    {
        var transaction = await db.Transactions.AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw NotFoundException.For("Transaction", id);
        return transaction.ToDto();
    }

    public async Task<TransactionResponse> CreateAsync(TransactionRequest request, CancellationToken ct)
    {
        var wallet = await FindWalletAsync(request.WalletId, ct);
        var category = await FindCategoryAsync(request.CategoryId, ct);
        category.EnsureAllows(request.Type!.Value);

        var transaction = new Transaction(
            request.Title, request.Amount!.Value, request.Type!.Value, request.Date!.Value,
            request.WalletId, request.CategoryId, request.Nif, request.Notes);

        await EnsureNotDuplicateAsync(transaction, excludeId: null, ct);

        db.Transactions.Add(transaction);
        wallet.Apply(transaction);
        await db.SaveChangesAsync(ct);

        return transaction.ToDto();
    }

    public async Task UpdateAsync(int id, TransactionRequest request, CancellationToken ct)
    {
        var transaction = await db.Transactions.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw NotFoundException.For("Transaction", id);

        var oldWallet = await FindWalletAsync(transaction.WalletId, ct);
        var newWallet = request.WalletId == oldWallet.Id ? oldWallet : await FindWalletAsync(request.WalletId, ct);
        var category = await FindCategoryAsync(request.CategoryId, ct);
        category.EnsureAllows(request.Type!.Value);

        // Take the old values off the old wallet, change the transaction, then put the new values on.
        oldWallet.Revert(transaction);
        transaction.Update(
            request.Title, request.Amount!.Value, request.Type!.Value, request.Date!.Value,
            request.WalletId, request.CategoryId, request.Nif, request.Notes);
        newWallet.Apply(transaction);

        await EnsureNotDuplicateAsync(transaction, excludeId: transaction.Id, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var transaction = await db.Transactions.FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw NotFoundException.For("Transaction", id);
        var wallet = await FindWalletAsync(transaction.WalletId, ct);

        wallet.Revert(transaction);
        db.Transactions.Remove(transaction);
        await db.SaveChangesAsync(ct);
    }

    private async Task<Wallet> FindWalletAsync(int walletId, CancellationToken ct) =>
        await db.Wallets.FirstOrDefaultAsync(w => w.Id == walletId, ct)
        ?? throw NotFoundException.For("Wallet", walletId);

    private async Task<Category> FindCategoryAsync(int categoryId, CancellationToken ct) =>
        await db.Categories.AsNoTracking().FirstOrDefaultAsync(c => c.Id == categoryId, ct)
        ?? throw NotFoundException.For("Category", categoryId);

    /// <summary>Same wallet, title, amount and day counts as a duplicate.</summary>
    private async Task EnsureNotDuplicateAsync(Transaction candidate, int? excludeId, CancellationToken ct)
    {
        var dayStart = candidate.Date.Date;
        var dayEnd = dayStart.AddDays(1);

        var exists = await db.Transactions.AsNoTracking().AnyAsync(t =>
            t.WalletId == candidate.WalletId &&
            t.Title == candidate.Title &&
            t.Amount == candidate.Amount &&
            t.Date >= dayStart && t.Date < dayEnd &&
            (excludeId == null || t.Id != excludeId), ct);

        if (exists)
            throw new ConflictException(
                $"A transaction '{candidate.Title}' of {candidate.Amount} already exists in this wallet on {dayStart:yyyy-MM-dd}.");
    }
}
