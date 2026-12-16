using System.Net;
using System.Net.Http.Json;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Features.Categories;

namespace ExpenseTracker.Tests.Integration;

[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
public class CategoriesApiTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Seeded_categories_are_listed()
    {
        var categories = await Client.GetFromJsonAsync<List<CategoryResponse>>("/api/categories", Json);
        Assert.Contains(categories!, c => c.Name == "Groceries" && c.Kind == CategoryKind.Expense);
        Assert.Contains(categories!, c => c.Name == "Salary" && c.Kind == CategoryKind.Income);
    }

    [Fact]
    public async Task Create_get_update_delete()
    {
        var created = await CreateCategory(CategoryKind.Expense);
        Assert.Equal("#08d9d6", created.Color);

        var newName = Unique("Renamed");
        var update = await Client.PutAsJsonAsync($"/api/categories/{created.Id}",
            new CategoryRequest { Name = newName, Kind = CategoryKind.Both, Icon = "🍕" }, Json);
        Assert.Equal(HttpStatusCode.NoContent, update.StatusCode);

        var fetched = await Client.GetFromJsonAsync<CategoryResponse>($"/api/categories/{created.Id}", Json);
        Assert.Equal(newName, fetched!.Name);
        Assert.Equal(CategoryKind.Both, fetched.Kind);
        Assert.Equal("🍕", fetched.Icon);
        Assert.Null(fetched.Color);

        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync($"/api/categories/{created.Id}")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync($"/api/categories/{created.Id}")).StatusCode);
    }

    [Fact]
    public async Task Duplicate_name_returns_409_case_insensitive()
    {
        var name = Unique("Dup");
        await CreateCategory(CategoryKind.Expense, name);

        var response = await Client.PostAsJsonAsync("/api/categories",
            new CategoryRequest { Name = name.ToUpperInvariant(), Kind = CategoryKind.Expense }, Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Category_in_use_cannot_be_deleted()
    {
        var category = await CreateCategory(CategoryKind.Expense);
        var wallet = await CreateWallet();
        await CreateTx(Request(wallet.Id, 3m, TransactionType.Expense, categoryId: category.Id));

        var response = await Client.DeleteAsync($"/api/categories/{category.Id}");

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Contains("used by 1 transaction", await response.Content.ReadAsStringAsync());
    }

    [Fact]
    public async Task Kind_change_that_breaks_existing_transactions_returns_409()
    {
        var category = await CreateCategory(CategoryKind.Expense);
        var wallet = await CreateWallet();
        await CreateTx(Request(wallet.Id, 3m, TransactionType.Expense, categoryId: category.Id));

        var response = await Client.PutAsJsonAsync($"/api/categories/{category.Id}",
            new CategoryRequest { Name = category.Name, Kind = CategoryKind.Income }, Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task Missing_kind_returns_400()
    {
        var response = await Client.PostAsJsonAsync("/api/categories", new { name = Unique("NoKind") }, Json);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
