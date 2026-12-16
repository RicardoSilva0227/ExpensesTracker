using ExpenseTrackerAPI.Common;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Features.Categories;

public sealed class CategoryHandlers(AppDbContext db)
{
    public async Task<IReadOnlyList<CategoryResponse>> ListAsync(CancellationToken ct)
    {
        var categories = await db.Categories.AsNoTracking().OrderBy(c => c.Kind).ThenBy(c => c.Name).ToListAsync(ct);
        return categories.Select(c => c.ToDto()).ToList();
    }

    public async Task<CategoryResponse> GetAsync(int id, CancellationToken ct) =>
        (await FindAsync(id, ct, tracking: false)).ToDto();

    public async Task<CategoryResponse> CreateAsync(CategoryRequest request, CancellationToken ct)
    {
        var category = new Category(request.Name, request.Kind!.Value, request.Icon, request.Color);
        await EnsureNameIsFreeAsync(category.Name, excludeId: null, ct);

        db.Categories.Add(category);
        await db.SaveChangesAsync(ct);
        return category.ToDto();
    }

    public async Task UpdateAsync(int id, CategoryRequest request, CancellationToken ct)
    {
        var category = await FindAsync(id, ct, tracking: true);
        var kind = request.Kind!.Value;

        if (kind != category.Kind && kind != CategoryKind.Both)
        {
            var conflictingType = kind == CategoryKind.Income ? TransactionType.Expense : TransactionType.Income;
            if (await db.Transactions.AnyAsync(t => t.CategoryId == id && t.Type == conflictingType, ct))
                throw new ConflictException(
                    $"Some {conflictingType.ToString().ToLowerInvariant()} transactions use this category, so it can't become {kind.ToString().ToLowerInvariant()} only.");
        }

        category.Update(request.Name, kind, request.Icon, request.Color);
        await EnsureNameIsFreeAsync(category.Name, excludeId: id, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct)
    {
        var category = await FindAsync(id, ct, tracking: true);
        var inUse = await db.Transactions.CountAsync(t => t.CategoryId == id, ct);
        if (inUse > 0)
            throw new ConflictException(
                $"Category '{category.Name}' is used by {inUse} transaction{(inUse == 1 ? "" : "s")}. Move them to another category first.");

        db.Categories.Remove(category);
        await db.SaveChangesAsync(ct);
    }

    private async Task<Category> FindAsync(int id, CancellationToken ct, bool tracking)
    {
        var query = tracking ? db.Categories : db.Categories.AsNoTracking();
        return await query.FirstOrDefaultAsync(c => c.Id == id, ct) ?? throw NotFoundException.For("Category", id);
    }

    private async Task EnsureNameIsFreeAsync(string name, int? excludeId, CancellationToken ct)
    {
        var lower = name.ToLower();
        if (await db.Categories.AnyAsync(c => c.Name.ToLower() == lower && (excludeId == null || c.Id != excludeId), ct))
            throw new ConflictException($"A category named '{name}' already exists.");
    }
}
