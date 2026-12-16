using ExpenseTrackerAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Features.Currencies;

public sealed record CurrencyResponse(string Code, string Name, string Symbol, int DecimalPlaces, string CultureCode);

/// <summary>Read-only reference data.</summary>
[ApiController]
[Route("api/currencies")]
[Produces("application/json")]
public sealed class CurrenciesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CurrencyResponse>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<CurrencyResponse>> List(CancellationToken ct) =>
        await db.Currencies.AsNoTracking()
            .OrderBy(c => c.Acronym)
            .Select(c => new CurrencyResponse(c.Acronym, c.Name, c.Symbol, c.DecimalPlaces, c.CultureCode))
            .ToListAsync(ct);
}
