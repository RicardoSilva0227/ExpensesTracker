using Microsoft.AspNetCore.Mvc;

namespace ExpenseTrackerAPI.Features.Wallets;

[ApiController]
[Route("api/wallets")]
[Produces("application/json")]
[Consumes("application/json")]
public sealed class WalletsController(WalletHandlers handlers) : ControllerBase
{
    [HttpGet]
    [ProducesResponseType<IReadOnlyList<WalletResponse>>(StatusCodes.Status200OK)]
    public Task<IReadOnlyList<WalletResponse>> List(CancellationToken ct) => handlers.ListAsync(ct);

    [HttpGet("{id:int}")]
    [ProducesResponseType<WalletResponse>(StatusCodes.Status200OK)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public Task<WalletResponse> Get(int id, CancellationToken ct) => handlers.GetAsync(id, ct);

    [HttpPost]
    [ProducesResponseType<WalletResponse>(StatusCodes.Status201Created)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<WalletResponse>> Create(CreateWalletRequest request, CancellationToken ct)
    {
        var created = await handlers.CreateAsync(request, ct);
        return CreatedAtAction(nameof(Get), new { id = created.Id }, created);
    }

    /// <summary>Changes name and currency only. The balance changes only through transactions.</summary>
    [HttpPut("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ValidationProblemDetails>(StatusCodes.Status400BadRequest)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Update(int id, UpdateWalletRequest request, CancellationToken ct)
    {
        await handlers.UpdateAsync(id, request, ct);
        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status404NotFound)]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status409Conflict)]
    public async Task<IActionResult> Delete(int id, CancellationToken ct)
    {
        await handlers.DeleteAsync(id, ct);
        return NoContent();
    }
}
