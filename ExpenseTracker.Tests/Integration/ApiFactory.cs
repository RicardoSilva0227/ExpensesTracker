using ExpenseTrackerAPI.Infrastructure;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Testcontainers.PostgreSql;

namespace ExpenseTracker.Tests.Integration;

/// <summary>
/// Runs the API against a throwaway PostgreSQL container (needs Docker).
/// Without Docker, set EXPENSETRACKER_TEST_DB to a connection string for a database whose
/// name ends in "_tests"; it is dropped and recreated on every run.
/// </summary>
public sealed class ApiFactory : WebApplicationFactory<Program>, IAsyncLifetime
{
    private const string ExternalDbVariable = "EXPENSETRACKER_TEST_DB";

    private readonly string? _externalConnection = Environment.GetEnvironmentVariable(ExternalDbVariable);
    private readonly PostgreSqlContainer? _container;

    public ApiFactory()
    {
        if (string.IsNullOrWhiteSpace(_externalConnection))
            _container = new PostgreSqlBuilder("postgres:18-alpine").Build();
        else if (!new Npgsql.NpgsqlConnectionStringBuilder(_externalConnection).Database!.EndsWith("_tests", StringComparison.Ordinal))
            throw new InvalidOperationException($"{ExternalDbVariable} must point at a database whose name ends in \"_tests\".");
    }

    private string ConnectionString => _container?.GetConnectionString() ?? _externalConnection!;

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, config) =>
            config.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["ConnectionStrings:DefaultConnection"] = ConnectionString,
            }));
    }

    public async Task InitializeAsync()
    {
        if (_container is not null)
            await _container.StartAsync();

        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>().Database;
        if (_container is null)
            await db.EnsureDeletedAsync();
        await db.MigrateAsync();
    }

    async Task IAsyncLifetime.DisposeAsync()
    {
        if (_container is not null)
            await _container.DisposeAsync();
        await base.DisposeAsync();
    }
}

[CollectionDefinition(Name)]
public sealed class ApiCollection : ICollectionFixture<ApiFactory>
{
    public const string Name = "api";
}
