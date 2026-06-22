using System.ComponentModel.DataAnnotations;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Application.Features.Documents;

public record DocumentDto
{
    public Guid Id { get; init; }
    public Guid TransactionId { get; init; }
    public string FileName { get; init; } = string.Empty;
    public string ContentType { get; init; } = string.Empty;
    public string Url { get; init; } = string.Empty;
    public DocumentStatus Status { get; init; }
    public string UploadedBy { get; init; } = string.Empty;
    public DateTimeOffset CreatedAt { get; init; }

    public static DocumentDto FromEntity(Document d) => new()
    {
        Id = d.Id,
        TransactionId = d.TransactionId,
        FileName = d.FileName,
        ContentType = d.ContentType,
        Url = d.Url,
        Status = d.Status,
        UploadedBy = d.UploadedBy?.FullName ?? string.Empty,
        CreatedAt = d.CreatedAt
    };
}

public record CreateDocumentRequest
{
    [Required]
    public string FileName { get; init; } = string.Empty;
    public string? ContentType { get; init; }
    [Required, Url]
    public string Url { get; init; } = string.Empty;
}

public record UpdateDocumentStatusRequest
{
    [Required]
    public DocumentStatus Status { get; init; }
}
