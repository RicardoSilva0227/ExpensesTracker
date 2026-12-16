using System.Text.RegularExpressions;

namespace ExpenseTrackerAPI.Domain;

/// <summary>
/// App-wide settings, stored as a single row. Passwords are never stored here:
/// they come from configuration (e.g. user-secrets Export:FtpPassword).
/// </summary>
public partial class Settings
{
    public const int SingletonId = 1;

    public int Id { get; private set; } = SingletonId;
    public string DefaultCurrencyCode { get; private set; } = "EUR";
    public string DateFormat { get; private set; } = "dd/MM/yyyy";
    public string Timezone { get; private set; } = "UTC";
    public int DefaultPageSize { get; private set; } = 20;

    public bool UseFtp { get; private set; }
    public string? FtpServer { get; private set; }
    public int? FtpPort { get; private set; }
    public string? FtpUsername { get; private set; }

    public bool UseSmtp { get; private set; }
    public string? SmtpServer { get; private set; }
    public int? SmtpPort { get; private set; }
    public string? SmtpUsername { get; private set; }

    public bool UseFolder { get; private set; }
    public string? FolderAddress { get; private set; }

    public DateTime? UpdatedAt { get; private set; }

    public static Settings CreateDefault() => new();

    public void UpdateGeneral(string defaultCurrencyCode, string dateFormat, string timezone, int defaultPageSize)
    {
        defaultCurrencyCode = (defaultCurrencyCode ?? string.Empty).Trim().ToUpperInvariant();
        if (!CurrencyCodePattern().IsMatch(defaultCurrencyCode))
            throw new DomainException("Default currency must be a 3-letter ISO code, e.g. EUR.");
        if (string.IsNullOrWhiteSpace(dateFormat))
            throw new DomainException("Date format is required.");
        if (string.IsNullOrWhiteSpace(timezone))
            throw new DomainException("Timezone is required.");
        if (defaultPageSize is < 1 or > 100)
            throw new DomainException("Default page size must be between 1 and 100.");

        DefaultCurrencyCode = defaultCurrencyCode;
        DateFormat = dateFormat.Trim();
        Timezone = timezone.Trim();
        DefaultPageSize = defaultPageSize;
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateFtp(bool use, string? server, int? port, string? username)
    {
        (UseFtp, FtpServer, FtpPort, FtpUsername) = ValidateHost("FTP", use, server, port, username);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateSmtp(bool use, string? server, int? port, string? username)
    {
        (UseSmtp, SmtpServer, SmtpPort, SmtpUsername) = ValidateHost("SMTP", use, server, port, username);
        UpdatedAt = DateTime.UtcNow;
    }

    public void UpdateFolder(bool use, string? folderAddress)
    {
        folderAddress = string.IsNullOrWhiteSpace(folderAddress) ? null : folderAddress.Trim();
        if (use && folderAddress is null)
            throw new DomainException("Folder address is required when folder export is on.");

        UseFolder = use;
        FolderAddress = folderAddress;
        UpdatedAt = DateTime.UtcNow;
    }

    private static (bool, string?, int?, string?) ValidateHost(string label, bool use, string? server, int? port, string? username)
    {
        server = string.IsNullOrWhiteSpace(server) ? null : server.Trim();
        username = string.IsNullOrWhiteSpace(username) ? null : username.Trim();
        if (use && server is null)
            throw new DomainException($"{label} server is required when {label} export is on.");
        if (port is < 1 or > 65535)
            throw new DomainException($"{label} port must be between 1 and 65535.");
        return (use, server, port, username);
    }

    [GeneratedRegex("^[A-Z]{3}$")]
    private static partial Regex CurrencyCodePattern();
}
