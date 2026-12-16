using System.Text.Json.Serialization;
using ExpenseTrackerAPI.Common;
using ExpenseTrackerAPI.Features.Transactions;
using ExpenseTrackerAPI.Features.Wallets;
using ExpenseTrackerAPI.Infrastructure;
using ExpenseTrackerAPI.Services;
using ExpenseTrackerAPI.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);
const string AllowFrontend = "_allowFrontend";

// The connection string comes from user-secrets in development (ConnectionStrings:DefaultConnection).
// It is read when the DbContext is built so tests can override it.
builder.Services.AddDbContext<AppDbContext>((sp, options) =>
    options.UseNpgsql(sp.GetRequiredService<IConfiguration>().GetConnectionString("DefaultConnection")));

builder.Services
    .AddControllers()
    .AddJsonOptions(o => o.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter()));

builder.Services.AddProblemDetails();
builder.Services.AddExceptionHandler<GlobalExceptionHandler>();

// Features
builder.Services.AddScoped<TransactionHandlers>();
builder.Services.AddScoped<WalletHandlers>();

// Not yet moved to features (phase 3)
builder.Services.AddScoped<ICurrencyService, CurrencyService>();
builder.Services.AddScoped<IConfigService, ConfigService>();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(o =>
{
    o.SupportNonNullableReferenceTypes();
    o.NonNullableReferenceTypesAsRequired();
    // Stable operation ids (e.g. TransactionsList) give readable names in the generated Angular client.
    o.CustomOperationIds(api => api.ActionDescriptor.RouteValues.TryGetValue("controller", out var controller)
        && api.ActionDescriptor.RouteValues.TryGetValue("action", out var action)
            ? $"{controller}{action}"
            : null);
});

builder.Services.AddCors(options =>
{
    options.AddPolicy(AllowFrontend, policy => policy
        .WithOrigins(
            "http://localhost:4200",
            "https://expense-tracker-of722pyyo-ricardosilvaa2002-8896s-projects.vercel.app")
        .AllowAnyMethod()
        .AllowAnyHeader()
        .AllowCredentials());
});

var app = builder.Build();

app.UseExceptionHandler();
app.UseStatusCodePages();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors(AllowFrontend);
app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

/// <summary>Exposed for integration tests (WebApplicationFactory).</summary>
public partial class Program;
