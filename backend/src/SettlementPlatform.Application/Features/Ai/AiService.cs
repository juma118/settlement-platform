using Microsoft.EntityFrameworkCore;
using SettlementPlatform.Application.Common.Exceptions;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Application.Features.Ai;

public class AiService
{
    private readonly IAppDbContext _db;
    private readonly IAiSummaryService _summaries;

    public AiService(IAppDbContext db, IAiSummaryService summaries)
    {
        _db = db;
        _summaries = summaries;
    }

    public async Task<TransactionSummaryDto> SummarizeTransactionAsync(Guid transactionId, CancellationToken ct = default)
    {
        var tx = await _db.Transactions
            .Include(t => t.Property)
            .Include(t => t.Buyer)
            .Include(t => t.Seller)
            .Include(t => t.Agent)
            .Include(t => t.Documents)
            .Include(t => t.StageHistory)
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == transactionId, ct)
            ?? throw new NotFoundException(nameof(Transaction), transactionId);

        var timeline = tx.StageHistory
            .OrderBy(h => h.CreatedAt)
            .Select(h => $"{h.FromStage} → {h.ToStage}")
            .ToList();

        var context = new TransactionSummaryContext
        {
            ReferenceCode = tx.ReferenceCode,
            PropertyTitle = tx.Property.Title,
            City = tx.Property.City,
            Amount = tx.Amount,
            Stage = tx.Stage,
            BuyerName = tx.Buyer.FullName,
            SellerName = tx.Seller.FullName,
            AgentName = tx.Agent?.FullName,
            DocumentCount = tx.Documents.Count,
            VerifiedDocumentCount = tx.Documents.Count(d => d.Status == DocumentStatus.Verified),
            StageTimeline = timeline
        };

        var result = await _summaries.SummarizeAsync(context, ct);
        return result with { TransactionId = transactionId };
    }
}
