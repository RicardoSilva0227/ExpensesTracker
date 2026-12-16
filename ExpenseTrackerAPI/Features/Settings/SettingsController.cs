using ExpenseTrackerAPI.Infrastructure;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ExpenseTrackerAPI.Features.Settings;

[ApiController]
[Route("api/settings")]
[Produces("application/json")]
[Consumes("application/json")]
public sealed class SettingsController(AppDbContext db) : ControllerBase
{
    /// <summary>Returns the settings, creating the default row the first time.</summary>
    [HttpGet]
    [ProducesResponseType<SettingsDto>(StatusCodes.Status200OK)]
    public async Task<SettingsDto> Get(CancellationToken ct) => (await GetOrCreateAsync(ct)).ToDto();

    [HttpPut]
    [ProducesResponseType<SettingsDto>(StatusCodes.Status200OK)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<SettingsDto> Update(SettingsDto request, CancellationToken ct)
    {
        var currencyCode = request.DefaultCurrencyCode.ToUpperInvariant();
        if (!await db.Currencies.AnyAsync(c => c.Acronym == currencyCode, ct))
            throw new Domain.DomainException($"Unknown currency '{currencyCode}'.");

        var settings = await GetOrCreateAsync(ct);
        settings.UpdateGeneral(currencyCode, request.DateFormat, request.Timezone, request.DefaultPageSize);
        settings.UpdateFtp(request.UseFtp, request.FtpServer, request.FtpPort, request.FtpUsername);
        settings.UpdateSmtp(request.UseSmtp, request.SmtpServer, request.SmtpPort, request.SmtpUsername);
        settings.UpdateFolder(request.UseFolder, request.FolderAddress);
        await db.SaveChangesAsync(ct);
        return settings.ToDto();
    }

    private async Task<Domain.Settings> GetOrCreateAsync(CancellationToken ct)
    {
        var settings = await db.Settings.FirstOrDefaultAsync(ct);
        if (settings is not null)
            return settings;

        settings = Domain.Settings.CreateDefault();
        db.Settings.Add(settings);
        try
        {
            await db.SaveChangesAsync(ct);
        }
        catch (DbUpdateException)
        {
            // Another request created it first.
            db.ChangeTracker.Clear();
            settings = await db.Settings.FirstAsync(ct);
        }
        return settings;
    }
}
