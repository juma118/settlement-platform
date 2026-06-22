using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SettlementPlatform.Application.Features.Ai;

namespace SettlementPlatform.Api.Controllers;

[ApiController]
[Route("api/ai")]
[Authorize]
public class AiController : ControllerBase
{
    private readonly AiService _ai;

    public AiController(AiService ai) => _ai = ai;

    [HttpPost("transaction-summary/{transactionId:guid}")]
    public async Task<ActionResult<TransactionSummaryDto>> TransactionSummary(Guid transactionId, CancellationToken ct)
        => Ok(await _ai.SummarizeTransactionAsync(transactionId, ct));
}
