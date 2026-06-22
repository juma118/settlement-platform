using SettlementPlatform.Domain.Common;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Domain.Entities;

public class Document : AuditableEntity
{
    public Guid TransactionId { get; set; }
    public Transaction Transaction { get; set; } = null!;

    public string FileName { get; set; } = string.Empty;
    public string ContentType { get; set; } = "application/octet-stream";
    public string Url { get; set; } = string.Empty;
    public DocumentStatus Status { get; set; } = DocumentStatus.Pending;

    public Guid UploadedById { get; set; }
    public User UploadedBy { get; set; } = null!;
}
