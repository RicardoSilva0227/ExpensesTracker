using System.ComponentModel.DataAnnotations;
using ExpenseTrackerAPI.Domain;
using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Features.Transactions;

/// <summary>Body for creating or updating a transaction.</summary>
public sealed record TransactionRequest
{
    [Required, StringLength(Transaction.TitleMaxLength, MinimumLength = 1)]
    public string Title { get; init; } = string.Empty;

    [Required]
    [Range(typeof(decimal), "0.01", "9999999999999999.99",
        ParseLimitsInInvariantCulture = true, ConvertValueInInvariantCulture = true,
        ErrorMessage = "Amount must be greater than zero.")]
    public decimal? Amount { get; init; }

    [Required, EnumDataType(typeof(TransactionType))]
    public TransactionType? Type { get; init; }

    /// <summary>Stored as UTC. A value without an offset is read as UTC.</summary>
    [Required]
    public DateTime? Date { get; init; }

    [Range(1, int.MaxValue)]
    public int WalletId { get; init; }

    [Range(1, int.MaxValue)]
    public int CategoryId { get; init; }

    /// <summary>Optional Portuguese tax number, exactly 9 digits.</summary>
    [RegularExpression(@"^\d{9}$", ErrorMessage = "NIF must be exactly 9 digits.")]
    public string? Nif { get; init; }

    [StringLength(Transaction.NotesMaxLength)]
    public string? Notes { get; init; }
}

public sealed record TransactionResponse(
    int Id,
    string Title,
    decimal Amount,
    TransactionType Type,
    DateTime Date,
    string? Nif,
    string? Notes,
    int WalletId,
    int CategoryId,
    DateTime CreatedAt);

/// <summary>Query string for listing transactions.</summary>
public sealed record TransactionQuery
{
    /// <summary>Inclusive start day (UTC).</summary>
    [FromQuery(Name = "from")]
    public DateTime? From { get; init; }

    /// <summary>Inclusive end day (UTC): the whole day is included.</summary>
    [FromQuery(Name = "to")]
    public DateTime? To { get; init; }

    [FromQuery(Name = "walletId")]
    public int? WalletId { get; init; }

    [FromQuery(Name = "categoryId")]
    public int? CategoryId { get; init; }

    [FromQuery(Name = "type")]
    public TransactionType? Type { get; init; }

    [Range(1, int.MaxValue)]
    [FromQuery(Name = "page")]
    public int Page { get; init; } = 1;

    [Range(1, 100)]
    [FromQuery(Name = "pageSize")]
    public int PageSize { get; init; } = 20;
}

public static class TransactionMappings
{
    public static TransactionResponse ToDto(this Transaction t) => new(
        t.Id, t.Title, t.Amount, t.Type, t.Date, t.Nif, t.Notes, t.WalletId, t.CategoryId, t.CreatedAt);
}
