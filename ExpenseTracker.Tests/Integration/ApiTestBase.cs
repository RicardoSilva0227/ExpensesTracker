using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Features.Categories;
using ExpenseTrackerAPI.Features.Transactions;
using ExpenseTrackerAPI.Features.Wallets;

namespace ExpenseTracker.Tests.Integration;

/// <summary>Shared helpers for API tests. All tests share one database, so each test uses its own wallets and names.</summary>
public abstract class ApiTestBase(ApiFactory factory)
{
    protected const int GroceriesCategoryId = 1;
    protected const int SalaryCategoryId = 11;

    protected static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    protected static readonly DateTime Today = DateTime.UtcNow.Date;

    protected HttpClient Client { get; } = factory.CreateClient();

    protected static string Unique(string prefix) => $"{prefix} {Guid.NewGuid():N}"[..Math.Min(prefix.Length + 9, 100)];

    protected async Task<WalletResponse> CreateWallet(decimal opening = 100m)
    {
        var response = await Client.PostAsJsonAsync("/api/wallets",
            new CreateWalletRequest { Name = Unique("Wallet"), CurrencyCode = "EUR", OpeningBalance = opening }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<WalletResponse>(Json))!;
    }

    protected async Task<CategoryResponse> CreateCategory(CategoryKind kind, string? name = null)
    {
        var response = await Client.PostAsJsonAsync("/api/categories",
            new CategoryRequest { Name = name ?? Unique("Category"), Kind = kind, Color = "#08d9d6" }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<CategoryResponse>(Json))!;
    }

    protected async Task<decimal> Balance(int walletId) =>
        (await Client.GetFromJsonAsync<WalletResponse>($"/api/wallets/{walletId}", Json))!.Balance;

    protected static TransactionRequest Request(
        int walletId, decimal amount, TransactionType type, string title = "Test", int? categoryId = null, DateTime? date = null) => new()
        {
            Title = title,
            Amount = amount,
            Type = type,
            Date = date ?? Today,
            WalletId = walletId,
            CategoryId = categoryId ?? (type == TransactionType.Income ? SalaryCategoryId : GroceriesCategoryId),
        };

    protected async Task<TransactionResponse> CreateTx(TransactionRequest request)
    {
        var response = await Client.PostAsJsonAsync("/api/transactions", request, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        return (await response.Content.ReadFromJsonAsync<TransactionResponse>(Json))!;
    }
}
