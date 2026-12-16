using System.ComponentModel.DataAnnotations;
using ExpenseTrackerAPI.Domain;

namespace ExpenseTrackerAPI.Features.Wallets;

public sealed record CreateWalletRequest
{
    [Required, StringLength(Wallet.NameMaxLength, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    /// <summary>3-letter ISO currency code, e.g. EUR.</summary>
    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Currency code must be a 3-letter ISO code, e.g. EUR.")]
    public string CurrencyCode { get; init; } = string.Empty;

    public decimal OpeningBalance { get; init; }
}

public sealed record UpdateWalletRequest
{
    [Required, StringLength(Wallet.NameMaxLength, MinimumLength = 1)]
    public string Name { get; init; } = string.Empty;

    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Currency code must be a 3-letter ISO code, e.g. EUR.")]
    public string CurrencyCode { get; init; } = string.Empty;
}

public sealed record WalletResponse(
    int Id,
    string Name,
    string CurrencyCode,
    decimal OpeningBalance,
    decimal Balance,
    DateTime CreatedAt);

public static class WalletMappings
{
    public static WalletResponse ToDto(this Wallet w) =>
        new(w.Id, w.Name, w.CurrencyCode, w.OpeningBalance, w.Balance, w.CreatedAt);
}
