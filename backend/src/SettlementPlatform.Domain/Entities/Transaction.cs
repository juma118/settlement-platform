using SettlementPlatform.Domain.Common;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Domain.Entities;

public class Transaction : AuditableEntity
{
    public string ReferenceCode { get; set; } = string.Empty;

    public Guid PropertyId { get; set; }
    public Property Property { get; set; } = null!;

    public Guid BuyerId { get; set; }
    public User Buyer { get; set; } = null!;

    public Guid SellerId { get; set; }
    public User Seller { get; set; } = null!;

    public Guid? AgentId { get; set; }
    public User? Agent { get; set; }

    public decimal Amount { get; set; }
    public TransactionStage Stage { get; set; } = TransactionStage.Draft;
    public string? Notes { get; set; }

    public ICollection<TransactionStageHistory> StageHistory { get; set; } = new List<TransactionStageHistory>();
    public ICollection<Document> Documents { get; set; } = new List<Document>();
}
