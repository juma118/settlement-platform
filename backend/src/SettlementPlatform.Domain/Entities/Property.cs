using SettlementPlatform.Domain.Common;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Domain.Entities;

public class Property : AuditableEntity
{
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Address { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public PropertyStatus Status { get; set; } = PropertyStatus.Available;
    public string? ImageUrl { get; set; }

    public Guid OwnerId { get; set; }
    public User Owner { get; set; } = null!;

    public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
}
