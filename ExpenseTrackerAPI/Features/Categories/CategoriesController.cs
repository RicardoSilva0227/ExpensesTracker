using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Features.Categories;

public sealed record CategoryResponse(int Id, string Name, string? Icon, string? Color, CategoryKind Kind);

[ApiController]
[Route("api/categories")]
[Produces("application/json")]
public sealed class CategoriesController(AppDbContext db) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<CategoryResponse>>(StatusCodes.Status200OK)]
    public async Task<IReadOnlyList<CategoryResponse>> List(CancellationToken ct) =>
        await db.Categories.AsNoTracking()
            .OrderBy(c => c.Kind).ThenBy(c => c.Name)
            .Select(c => new CategoryResponse(c.Id, c.Name, c.Icon, c.Color, c.Kind))
            .ToListAsync(ct);
}
