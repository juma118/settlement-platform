using SettlementPlatform.Application.Features.Ai;

namespace SettlementPlatform.Application.Common.Interfaces;

public interface IAiSummaryService
{
    Task<TransactionSummaryDto> SummarizeAsync(TransactionSummaryContext context, CancellationToken cancellationToken = default);
}
