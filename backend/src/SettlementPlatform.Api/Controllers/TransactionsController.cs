using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SettlementPlatform.Application.Features.Ai;
using SettlementPlatform.Application.Features.Documents;
using SettlementPlatform.Application.Features.Transactions;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Api.Controllers;

[ApiController]
[Route("api/transactions")]
[Authorize]
public class TransactionsController : ControllerBase
{
    private readonly TransactionService _transactions;
    private readonly DocumentService _documents;
    private readonly AiService _ai;

    public TransactionsController(TransactionService transactions, DocumentService documents, AiService ai)
    {
        _transactions = transactions;
        _documents = documents;
        _ai = ai;
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TransactionDto>>> GetAll([FromQuery] TransactionStage? stage, CancellationToken ct)
        => Ok(await _transactions.GetAllAsync(stage, ct));

    [HttpGet("{id:guid}")]
    public async Task<ActionResult<TransactionDto>> GetById(Guid id, CancellationToken ct)
        => Ok(await _transactions.GetByIdAsync(id, ct));

    [HttpPost]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Agent},{RoleNames.Buyer}")]
    public async Task<ActionResult<TransactionDto>> Create(CreateTransactionRequest request, CancellationToken ct)
    {
        var created = await _transactions.CreateAsync(request, ct);
        return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
    }

    [HttpPatch("{id:guid}/stage")]
    [Authorize(Roles = $"{RoleNames.Admin},{RoleNames.Agent},{RoleNames.Seller}")]
    public async Task<ActionResult<TransactionDto>> AdvanceStage(Guid id, AdvanceStageRequest request, CancellationToken ct)
        => Ok(await _transactions.AdvanceStageAsync(id, request, ct));

    [HttpGet("{id:guid}/documents")]
    public async Task<ActionResult<IReadOnlyList<DocumentDto>>> GetDocuments(Guid id, CancellationToken ct)
        => Ok(await _documents.GetForTransactionAsync(id, ct));

    [HttpPost("{id:guid}/documents")]
    public async Task<ActionResult<DocumentDto>> AddDocument(Guid id, CreateDocumentRequest request, CancellationToken ct)
        => Ok(await _documents.AddAsync(id, request, ct));

    [HttpPost("{id:guid}/ai-summary")]
    public async Task<ActionResult<TransactionSummaryDto>> Summarize(Guid id, CancellationToken ct)
        => Ok(await _ai.SummarizeTransactionAsync(id, ct));
}
