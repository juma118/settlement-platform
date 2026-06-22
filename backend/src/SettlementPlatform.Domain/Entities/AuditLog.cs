using SettlementPlatform.Domain.Common;

namespace SettlementPlatform.Domain.Entities;

public class AuditLog : AuditableEntity
{
    public string Action { get; set; } = string.Empty;
    public string EntityName { get; set; } = string.Empty;
    public string? EntityId { get; set; }
    public Guid? UserId { get; set; }
    public string? Details { get; set; }
}
