using System.ComponentModel.DataAnnotations;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Application.Features.Transactions;

public record TransactionDto
{
    public Guid Id { get; init; }
    public string ReferenceCode { get; init; } = string.Empty;
    public Guid PropertyId { get; init; }
    public string PropertyTitle { get; init; } = string.Empty;
    public Guid BuyerId { get; init; }
    public string BuyerName { get; init; } = string.Empty;
    public Guid SellerId { get; init; }
    public string SellerName { get; init; } = string.Empty;
    public Guid? AgentId { get; init; }
    public string? AgentName { get; init; }
    public decimal Amount { get; init; }
    public TransactionStage Stage { get; init; }
    public IReadOnlyList<TransactionStage> AllowedNextStages { get; init; } = Array.Empty<TransactionStage>();
    public string? Notes { get; init; }
    public DateTimeOffset CreatedAt { get; init; }
    public IReadOnlyList<StageHistoryDto> History { get; init; } = Array.Empty<StageHistoryDto>();
}

public record StageHistoryDto
{
    public TransactionStage FromStage { get; init; }
    public TransactionStage ToStage { get; init; }
    public string ChangedBy { get; init; } = string.Empty;
    public string? Comment { get; init; }
    public DateTimeOffset ChangedAt { get; init; }
}

public record CreateTransactionRequest
{
    [Required]
    public Guid PropertyId { get; init; }
    [Required]
    public Guid BuyerId { get; init; }
    public Guid? AgentId { get; init; }
    [Range(0, double.MaxValue)]
    public decimal Amount { get; init; }
    public string? Notes { get; init; }
}

public record AdvanceStageRequest
{
    [Required]
    public TransactionStage TargetStage { get; init; }
    public string? Comment { get; init; }
}
