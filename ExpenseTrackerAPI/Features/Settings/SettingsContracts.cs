using System.ComponentModel.DataAnnotations;

namespace ExpenseTrackerAPI.Features.Settings;

/// <summary>
/// App settings. FTP/SMTP passwords are deliberately not part of this contract:
/// they are read from configuration (Export:FtpPassword, Export:SmtpPassword).
/// </summary>
public sealed record SettingsDto
{
    [Required, RegularExpression("^[A-Za-z]{3}$", ErrorMessage = "Default currency must be a 3-letter ISO code, e.g. EUR.")]
    public string DefaultCurrencyCode { get; init; } = "EUR";

    [Required, StringLength(30)]
    public string DateFormat { get; init; } = "dd/MM/yyyy";

    [Required, StringLength(50)]
    public string Timezone { get; init; } = "UTC";

    [Range(1, 100)]
    public int DefaultPageSize { get; init; } = 20;

    public bool UseFtp { get; init; }

    [StringLength(255)]
    public string? FtpServer { get; init; }

    [Range(1, 65535)]
    public int? FtpPort { get; init; }

    [StringLength(255)]
    public string? FtpUsername { get; init; }

    public bool UseSmtp { get; init; }

    [StringLength(255)]
    public string? SmtpServer { get; init; }

    [Range(1, 65535)]
    public int? SmtpPort { get; init; }

    [StringLength(255)]
    public string? SmtpUsername { get; init; }

    public bool UseFolder { get; init; }

    [StringLength(300)]
    public string? FolderAddress { get; init; }
}

public static class SettingsMappings
{
    public static SettingsDto ToDto(this Domain.Settings s) => new()
    {
        DefaultCurrencyCode = s.DefaultCurrencyCode,
        DateFormat = s.DateFormat,
        Timezone = s.Timezone,
        DefaultPageSize = s.DefaultPageSize,
        UseFtp = s.UseFtp,
        FtpServer = s.FtpServer,
        FtpPort = s.FtpPort,
        FtpUsername = s.FtpUsername,
        UseSmtp = s.UseSmtp,
        SmtpServer = s.SmtpServer,
        SmtpPort = s.SmtpPort,
        SmtpUsername = s.SmtpUsername,
        UseFolder = s.UseFolder,
        FolderAddress = s.FolderAddress,
    };
}
