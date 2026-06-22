using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Application.Features.Ai;

public record TransactionSummaryContext
{
    public string ReferenceCode { get; init; } = string.Empty;
    public string PropertyTitle { get; init; } = string.Empty;
    public string City { get; init; } = string.Empty;
    public decimal Amount { get; init; }
    public TransactionStage Stage { get; init; }
    public string BuyerName { get; init; } = string.Empty;
    public string SellerName { get; init; } = string.Empty;
    public string? AgentName { get; init; }
    public int DocumentCount { get; init; }
    public int VerifiedDocumentCount { get; init; }
    public IReadOnlyList<string> StageTimeline { get; init; } = Array.Empty<string>();
}

public record TransactionSummaryDto
{
    public Guid TransactionId { get; init; }
    public string Summary { get; init; } = string.Empty;
    public IReadOnlyList<string> KeyInsights { get; init; } = Array.Empty<string>();
    public string Provider { get; init; } = string.Empty;
    public DateTimeOffset GeneratedAt { get; init; }
}
