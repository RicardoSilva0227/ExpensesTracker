using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using ExpenseTrackerAPI.Common;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Features.Transactions;
using ExpenseTrackerAPI.Features.Wallets;

namespace ExpenseTracker.Tests.Integration;

[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
public class TransactionsApiTests(ApiFactory factory)
{
    private const int GroceriesCategoryId = 1;
    private const int SalaryCategoryId = 11;

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly HttpClient _client = factory.CreateClient();
    private static readonly DateTime Today = DateTime.UtcNow.Date;

    private async Task<WalletResponse> CreateWallet(decimal opening = 100m)
    {
        var response = await _client.PostAsJsonAsync("/api/wallets",
            new CreateWalletRequest { Name = $"Wallet {Guid.NewGuid():N}", CurrencyCode = "EUR", OpeningBalance = opening }, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.Content.ReadFromJsonAsync<WalletResponse>(Json))!;
    }

    private async Task<decimal> Balance(int walletId) =>
        (await _client.GetFromJsonAsync<WalletResponse>($"/api/wallets/{walletId}", Json))!.Balance;

    private static TransactionRequest Request(
        int walletId, decimal amount, TransactionType type, string title = "Test", int? categoryId = null, DateTime? date = null) => new()
        {
            Title = title,
            Amount = amount,
            Type = type,
            Date = date ?? Today,
            WalletId = walletId,
            CategoryId = categoryId ?? (type == TransactionType.Income ? SalaryCategoryId : GroceriesCategoryId),
        };

    private async Task<TransactionResponse> CreateTx(TransactionRequest request)
    {
        var response = await _client.PostAsJsonAsync("/api/transactions", request, Json);
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);
        return (await response.Content.ReadFromJsonAsync<TransactionResponse>(Json))!;
    }

    [Fact]
    public async Task Creating_expense_and_income_updates_balance()
    {
        var wallet = await CreateWallet(100m);

        await CreateTx(Request(wallet.Id, 30m, TransactionType.Expense, "Lunch"));
        Assert.Equal(70m, await Balance(wallet.Id));

        await CreateTx(Request(wallet.Id, 50m, TransactionType.Income, "Salary"));
        Assert.Equal(120m, await Balance(wallet.Id));
    }

    [Fact]
    public async Task Updating_amount_and_type_keeps_balance_right()
    {
        var wallet = await CreateWallet(100m);
        var tx = await CreateTx(Request(wallet.Id, 30m, TransactionType.Expense));

        var amountChange = await _client.PutAsJsonAsync($"/api/transactions/{tx.Id}", Request(wallet.Id, 40m, TransactionType.Expense), Json);
        Assert.Equal(HttpStatusCode.NoContent, amountChange.StatusCode);
        Assert.Equal(60m, await Balance(wallet.Id));

        var typeChange = await _client.PutAsJsonAsync($"/api/transactions/{tx.Id}", Request(wallet.Id, 40m, TransactionType.Income), Json);
        Assert.Equal(HttpStatusCode.NoContent, typeChange.StatusCode);
        Assert.Equal(140m, await Balance(wallet.Id));
    }

    [Fact]
    public async Task Moving_transaction_to_another_wallet_moves_its_effect()
    {
        var from = await CreateWallet(100m);
        var to = await CreateWallet(200m);
        var tx = await CreateTx(Request(from.Id, 30m, TransactionType.Expense));

        var response = await _client.PutAsJsonAsync($"/api/transactions/{tx.Id}", Request(to.Id, 30m, TransactionType.Expense), Json);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(100m, await Balance(from.Id));
        Assert.Equal(170m, await Balance(to.Id));
        var moved = await _client.GetFromJsonAsync<TransactionResponse>($"/api/transactions/{tx.Id}", Json);
        Assert.Equal(to.Id, moved!.WalletId);
    }

    [Fact]
    public async Task Deleting_transaction_restores_balance()
    {
        var wallet = await CreateWallet(100m);
        var tx = await CreateTx(Request(wallet.Id, 50m, TransactionType.Income));
        Assert.Equal(150m, await Balance(wallet.Id));

        var response = await _client.DeleteAsync($"/api/transactions/{tx.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(100m, await Balance(wallet.Id));
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync($"/api/transactions/{tx.Id}")).StatusCode);
    }

    [Fact]
    public async Task List_filters_and_pages_newest_first()
    {
        var wallet = await CreateWallet(0m);
        for (var i = 1; i <= 3; i++)
            await CreateTx(Request(wallet.Id, i, TransactionType.Expense, $"Item {i}", date: Today.AddDays(-i)));
        await CreateTx(Request(wallet.Id, 5m, TransactionType.Income, "Pay"));

        var page = await _client.GetFromJsonAsync<PagedResult<TransactionResponse>>(
            $"/api/transactions?walletId={wallet.Id}&type=Expense&pageSize=2", Json);

        Assert.Equal(3, page!.TotalCount);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal("Item 1", page.Items[0].Title);
        Assert.Equal("Item 2", page.Items[1].Title);
    }

    [Fact]
    public async Task Missing_transaction_returns_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await _client.GetAsync("/api/transactions/999999")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _client.DeleteAsync("/api/transactions/999999")).StatusCode);
    }

    [Fact]
    public async Task Unknown_wallet_returns_404_problem_details()
    {
        var response = await _client.PostAsJsonAsync("/api/transactions", Request(999999, 10m, TransactionType.Expense), Json);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Duplicate_transaction_returns_409_and_balance_is_unchanged()
    {
        var wallet = await CreateWallet(100m);
        await CreateTx(Request(wallet.Id, 25m, TransactionType.Expense, "Netflix"));

        var response = await _client.PostAsJsonAsync("/api/transactions", Request(wallet.Id, 25m, TransactionType.Expense, "Netflix"), Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(75m, await Balance(wallet.Id));
    }

    [Fact]
    public async Task Invalid_request_returns_400()
    {
        var wallet = await CreateWallet();

        var negative = await _client.PostAsJsonAsync("/api/transactions", Request(wallet.Id, -5m, TransactionType.Expense), Json);
        var badNif = await _client.PostAsJsonAsync("/api/transactions",
            Request(wallet.Id, 5m, TransactionType.Expense) with { Nif = "12345" }, Json);
        var hugePage = await _client.GetAsync("/api/transactions?pageSize=500");

        Assert.Equal(HttpStatusCode.BadRequest, negative.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, badNif.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, hugePage.StatusCode);
        Assert.Equal(100m, await Balance(wallet.Id));
    }

    [Fact]
    public async Task Too_many_decimals_is_a_domain_error_400()
    {
        var wallet = await CreateWallet();
        var response = await _client.PostAsJsonAsync("/api/transactions", Request(wallet.Id, 1.234m, TransactionType.Expense), Json);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Wallet_with_transactions_cannot_be_deleted()
    {
        var wallet = await CreateWallet();
        await CreateTx(Request(wallet.Id, 5m, TransactionType.Expense));

        Assert.Equal(HttpStatusCode.Conflict, (await _client.DeleteAsync($"/api/wallets/{wallet.Id}")).StatusCode);

        var empty = await CreateWallet();
        Assert.Equal(HttpStatusCode.NoContent, (await _client.DeleteAsync($"/api/wallets/{empty.Id}")).StatusCode);
    }

    [Fact]
    public async Task Categories_are_seeded()
    {
        var categories = await _client.GetFromJsonAsync<List<JsonElement>>("/api/categories", Json);
        Assert.Equal(12, categories!.Count);
    }
}
