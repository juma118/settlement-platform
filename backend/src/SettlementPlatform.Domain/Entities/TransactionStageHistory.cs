using SettlementPlatform.Domain.Common;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Domain.Entities;

public class TransactionStageHistory : AuditableEntity
{
    public Guid TransactionId { get; set; }
    public Transaction Transaction { get; set; } = null!;

    public TransactionStage FromStage { get; set; }
    public TransactionStage ToStage { get; set; }

    public Guid ChangedById { get; set; }
    public User ChangedBy { get; set; } = null!;

    public string? Comment { get; set; }
}
