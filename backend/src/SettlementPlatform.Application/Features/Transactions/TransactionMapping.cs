using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Services;

namespace SettlementPlatform.Application.Features.Transactions;

internal static class TransactionMapping
{
    public static TransactionDto ToDto(Transaction t) => new()
    {
        Id = t.Id,
        ReferenceCode = t.ReferenceCode,
        PropertyId = t.PropertyId,
        PropertyTitle = t.Property?.Title ?? string.Empty,
        BuyerId = t.BuyerId,
        BuyerName = t.Buyer?.FullName ?? string.Empty,
        SellerId = t.SellerId,
        SellerName = t.Seller?.FullName ?? string.Empty,
        AgentId = t.AgentId,
        AgentName = t.Agent?.FullName,
        Amount = t.Amount,
        Stage = t.Stage,
        AllowedNextStages = TransactionStateMachine.NextStages(t.Stage).ToList(),
        Notes = t.Notes,
        CreatedAt = t.CreatedAt,
        History = t.StageHistory?
            .OrderBy(h => h.CreatedAt)
            .Select(h => new StageHistoryDto
            {
                FromStage = h.FromStage,
                ToStage = h.ToStage,
                ChangedBy = h.ChangedBy?.FullName ?? string.Empty,
                Comment = h.Comment,
                ChangedAt = h.CreatedAt
            })
            .ToList() ?? new List<StageHistoryDto>()
    };
}
