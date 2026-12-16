using System.Net;
using System.Net.Http.Json;
using ExpenseTrackerAPI.Common;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Features.Transactions;
using ExpenseTrackerAPI.Features.Wallets;

namespace ExpenseTracker.Tests.Integration;

[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
public class TransactionsApiTests(ApiFactory factory) : ApiTestBase(factory)
{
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

        var amountChange = await Client.PutAsJsonAsync($"/api/transactions/{tx.Id}", Request(wallet.Id, 40m, TransactionType.Expense), Json);
        Assert.Equal(HttpStatusCode.NoContent, amountChange.StatusCode);
        Assert.Equal(60m, await Balance(wallet.Id));

        var typeChange = await Client.PutAsJsonAsync($"/api/transactions/{tx.Id}", Request(wallet.Id, 40m, TransactionType.Income), Json);
        Assert.Equal(HttpStatusCode.NoContent, typeChange.StatusCode);
        Assert.Equal(140m, await Balance(wallet.Id));
    }

    [Fact]
    public async Task Moving_transaction_to_another_wallet_moves_its_effect()
    {
        var from = await CreateWallet(100m);
        var to = await CreateWallet(200m);
        var tx = await CreateTx(Request(from.Id, 30m, TransactionType.Expense));

        var response = await Client.PutAsJsonAsync($"/api/transactions/{tx.Id}", Request(to.Id, 30m, TransactionType.Expense), Json);

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(100m, await Balance(from.Id));
        Assert.Equal(170m, await Balance(to.Id));
        var moved = await Client.GetFromJsonAsync<TransactionResponse>($"/api/transactions/{tx.Id}", Json);
        Assert.Equal(to.Id, moved!.WalletId);
    }

    [Fact]
    public async Task Deleting_transaction_restores_balance()
    {
        var wallet = await CreateWallet(100m);
        var tx = await CreateTx(Request(wallet.Id, 50m, TransactionType.Income));
        Assert.Equal(150m, await Balance(wallet.Id));

        var response = await Client.DeleteAsync($"/api/transactions/{tx.Id}");

        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
        Assert.Equal(100m, await Balance(wallet.Id));
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync($"/api/transactions/{tx.Id}")).StatusCode);
    }

    [Fact]
    public async Task List_filters_and_pages_newest_first()
    {
        var wallet = await CreateWallet(0m);
        for (var i = 1; i <= 3; i++)
            await CreateTx(Request(wallet.Id, i, TransactionType.Expense, $"Item {i}", date: Today.AddDays(-i)));
        await CreateTx(Request(wallet.Id, 5m, TransactionType.Income, "Pay"));

        var page = await Client.GetFromJsonAsync<PagedResult<TransactionResponse>>(
            $"/api/transactions?walletId={wallet.Id}&type=Expense&pageSize=2", Json);

        Assert.Equal(3, page!.TotalCount);
        Assert.Equal(2, page.Items.Count);
        Assert.Equal("Item 1", page.Items[0].Title);
        Assert.Equal("Item 2", page.Items[1].Title);
    }

    [Fact]
    public async Task Missing_transaction_returns_404()
    {
        Assert.Equal(HttpStatusCode.NotFound, (await Client.GetAsync("/api/transactions/999999")).StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await Client.DeleteAsync("/api/transactions/999999")).StatusCode);
    }

    [Fact]
    public async Task Unknown_wallet_returns_404_problem_details()
    {
        var response = await Client.PostAsJsonAsync("/api/transactions", Request(999999, 10m, TransactionType.Expense), Json);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);
    }

    [Fact]
    public async Task Duplicate_transaction_returns_409_and_balance_is_unchanged()
    {
        var wallet = await CreateWallet(100m);
        await CreateTx(Request(wallet.Id, 25m, TransactionType.Expense, "Netflix"));

        var response = await Client.PostAsJsonAsync("/api/transactions", Request(wallet.Id, 25m, TransactionType.Expense, "Netflix"), Json);

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
        Assert.Equal(75m, await Balance(wallet.Id));
    }

    [Fact]
    public async Task Invalid_request_returns_400()
    {
        var wallet = await CreateWallet();

        var negative = await Client.PostAsJsonAsync("/api/transactions", Request(wallet.Id, -5m, TransactionType.Expense), Json);
        var badNif = await Client.PostAsJsonAsync("/api/transactions",
            Request(wallet.Id, 5m, TransactionType.Expense) with { Nif = "12345" }, Json);
        var hugePage = await Client.GetAsync("/api/transactions?pageSize=500");

        Assert.Equal(HttpStatusCode.BadRequest, negative.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, badNif.StatusCode);
        Assert.Equal(HttpStatusCode.BadRequest, hugePage.StatusCode);
        Assert.Equal(100m, await Balance(wallet.Id));
    }

    [Fact]
    public async Task Too_many_decimals_is_a_domain_error_400()
    {
        var wallet = await CreateWallet();
        var response = await Client.PostAsJsonAsync("/api/transactions", Request(wallet.Id, 1.234m, TransactionType.Expense), Json);
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task Wallet_with_transactions_cannot_be_deleted()
    {
        var wallet = await CreateWallet();
        await CreateTx(Request(wallet.Id, 5m, TransactionType.Expense));

        Assert.Equal(HttpStatusCode.Conflict, (await Client.DeleteAsync($"/api/wallets/{wallet.Id}")).StatusCode);

        var empty = await CreateWallet();
        Assert.Equal(HttpStatusCode.NoContent, (await Client.DeleteAsync($"/api/wallets/{empty.Id}")).StatusCode);
    }

    [Fact]
    public async Task Category_kind_must_match_transaction_type()
    {
        var wallet = await CreateWallet();

        var expenseOnSalary = await Client.PostAsJsonAsync("/api/transactions",
            Request(wallet.Id, 10m, TransactionType.Expense, categoryId: SalaryCategoryId), Json);
        Assert.Equal(HttpStatusCode.BadRequest, expenseOnSalary.StatusCode);

        var both = await CreateCategory(CategoryKind.Both);
        await CreateTx(Request(wallet.Id, 10m, TransactionType.Expense, "A", both.Id));
        await CreateTx(Request(wallet.Id, 10m, TransactionType.Income, "B", both.Id));

        var tx = await CreateTx(Request(wallet.Id, 5m, TransactionType.Expense, "C"));
        var switchToIncome = await Client.PutAsJsonAsync($"/api/transactions/{tx.Id}",
            Request(wallet.Id, 5m, TransactionType.Income, "C", GroceriesCategoryId), Json);
        Assert.Equal(HttpStatusCode.BadRequest, switchToIncome.StatusCode);
        Assert.Equal(95m, await Balance(wallet.Id));
    }
}
