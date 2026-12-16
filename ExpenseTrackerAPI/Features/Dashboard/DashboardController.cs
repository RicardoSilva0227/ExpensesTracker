using ExpenseTrackerAPI.Common;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Features.Transactions;
using ExpenseTrackerAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Features.Dashboard;

[ApiController]
[Route("api/dashboard")]
[Produces("application/json")]
public sealed class DashboardController(AppDbContext db) : ControllerBase
{
    /// <summary>
    /// Wallet balances (current), plus income, expense and spending by category for the range.
    /// Both dates are optional and inclusive by day (UTC). Totals add up all wallets, whatever their currency.
    /// </summary>
    [HttpGet("summary")]
    [ProducesResponseType<DashboardSummary>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<DashboardSummary> Summary([FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var start = from?.AsUtc().Date;
        var endExclusive = to?.AsUtc().Date.AddDays(1);
        if (start is not null && endExclusive is not null && start >= endExclusive)
            throw new DomainException("'from' must be on or before 'to'.");

        var inRange = db.Transactions.AsNoTracking();
        if (start is { } s) inRange = inRange.Where(t => t.Date >= s);
        if (endExclusive is { } e) inRange = inRange.Where(t => t.Date < e);

        var wallets = await db.Wallets.AsNoTracking()
            .OrderBy(w => w.Name)
            .Select(w => new DashboardWallet(w.Id, w.Name, w.CurrencyCode, w.Balance))
            .ToListAsync(ct);

        var totalsByType = await inRange
            .GroupBy(t => t.Type)
            .Select(g => new { Type = g.Key, Total = g.Sum(t => t.Amount) })
            .ToListAsync(ct);
        var income = totalsByType.FirstOrDefault(x => x.Type == TransactionType.Income)?.Total ?? 0m;
        var expense = totalsByType.FirstOrDefault(x => x.Type == TransactionType.Expense)?.Total ?? 0m;

        var byCategory = await inRange
            .Where(t => t.Type == TransactionType.Expense)
            .Join(db.Categories, t => t.CategoryId, c => c.Id, (t, c) => new { c.Id, c.Name, c.Color, t.Amount })
            .GroupBy(x => new { x.Id, x.Name, x.Color })
            .Select(g => new { g.Key.Id, g.Key.Name, g.Key.Color, Total = g.Sum(x => x.Amount) })
            .OrderByDescending(x => x.Total)
            .ToListAsync(ct);

        var latest = await inRange
            .OrderByDescending(t => t.Date).ThenByDescending(t => t.Id)
            .Take(10)
            .ToListAsync(ct);

        return new DashboardSummary(
            start, endExclusive?.AddDays(-1), wallets, income, expense, income - expense,
            byCategory.Select(x => new CategoryTotal(x.Id, x.Name, x.Color, x.Total)).ToList(),
            latest.Select(t => t.ToDto()).ToList());
    }
}
