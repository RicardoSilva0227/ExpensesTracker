using ExpenseTrackerAPI.Common;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Features.Wallets;

public sealed class WalletHandlers(AppDbContext db)
{
    public async Task<IReadOnlyList<WalletResponse>> ListAsync(CancellationToken ct)
    {
        var wallets = await db.Wallets.AsNoTracking().OrderBy(w => w.Name).ToListAsync(ct);
        return wallets.Select(w => w.ToDto()).ToList();
    }

    public async Task<WalletResponse> GetAsync(int id, CancellationToken ct)
    {
        var wallet = await db.Wallets.AsNoTracking().FirstOrDefaultAsync(w => w.Id == id, ct)
            ?? throw NotFoundException.For("Wallet", id);
        return wallet.ToDto();
    }

    public async Task<WalletResponse> CreateAsync(CreateWalletRequest request, CancellationToken ct)
    {
        var wallet = new Wallet(request.Name, request.CurrencyCode, request.OpeningBalance);
        db.Wallets.Add(wallet);
        await db.SaveChangesAsync(ct);
        return wallet.ToDto();
    }

    public async Task UpdateAsync(int id, UpdateWalletRequest request, CancellationToken ct)
    {
        var wallet = await db.Wallets.FirstOrDefaultAsync(w => w.Id == id, ct)
            ?? throw NotFoundException.For("Wallet", id);
        wallet.Update(request.Name, request.CurrencyCode);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var wallet = await db.Wallets.FirstOrDefaultAsync(w => w.Id == id, ct)
            ?? throw NotFoundException.For("Wallet", id);

        if (await db.Transactions.AnyAsync(t => t.WalletId == id, ct))
            throw new ConflictException("This wallet still has transactions. Delete or move them first.");

        db.Wallets.Remove(wallet);
        await db.SaveChangesAsync(ct);
    }
}
