using System.Net;
using System.Net.Http.Json;
using ExpenseTrackerAPI.Domain;
using ExpenseTrackerAPI.Features.Dashboard;

namespace ExpenseTracker.Tests.Integration;

[Collection(ApiCollection.Name)]
[Trait("Category", "Integration")]
public class DashboardApiTests(ApiFactory factory) : ApiTestBase(factory)
{
    [Fact]
    public async Task Summary_totals_a_known_set_of_transactions()
    {
        // Other tests write "today", so this test uses its own days far in the past.
        var day = new DateTime(2001, 3, 10, 0, 0, 0, DateTimeKind.Utc);
        var wallet = await CreateWallet(1000m);
        var food = await CreateCategory(CategoryKind.Expense);
        var rent = await CreateCategory(CategoryKind.Expense);

        await CreateTx(Request(wallet.Id, 2000m, TransactionType.Income, "Salary", date: day));
        await CreateTx(Request(wallet.Id, 700m, TransactionType.Expense, "Rent", rent.Id, day.AddDays(1)));
        await CreateTx(Request(wallet.Id, 40m, TransactionType.Expense, "Lunch", food.Id, day.AddDays(2)));
        await CreateTx(Request(wallet.Id, 60m, TransactionType.Expense, "Dinner", food.Id, day.AddDays(3)));
        await CreateTx(Request(wallet.Id, 999m, TransactionType.Expense, "Outside range", food.Id, day.AddDays(40)));

        var summary = await Client.GetFromJsonAsync<DashboardSummary>(
            $"/api/dashboard/summary?from={day:yyyy-MM-dd}&to={day.AddDays(3):yyyy-MM-dd}", Json);

        Assert.Equal(2000m, summary!.TotalIncome);
        Assert.Equal(800m, summary.TotalExpense);
        Assert.Equal(1200m, summary.Net);

        Assert.Equal(2, summary.ExpensesByCategory.Count);
        Assert.Equal((rent.Id, 700m), (summary.ExpensesByCategory[0].Id, summary.ExpensesByCategory[0].Total));
        Assert.Equal((food.Id, 100m), (summary.ExpensesByCategory[1].Id, summary.ExpensesByCategory[1].Total));

        Assert.Equal(["Dinner", "Lunch", "Rent", "Salary"], summary.LatestTransactions.Select(t => t.Title));

        // Balance is current, not limited to the range: 1000 + 2000 - 700 - 40 - 60 - 999.
        Assert.Equal(1201m, summary.Wallets.Single(w => w.Id == wallet.Id).Balance);
    }

    [Fact]
    public async Task From_after_to_returns_400()
    {
        var response = await Client.GetAsync("/api/dashboard/summary?from=2026-12-10&to=2026-12-01");
        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }
}
