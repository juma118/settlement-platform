using Microsoft.EntityFrameworkCore;
using SettlementPlatform.Application.Common.Exceptions;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Domain.Entities;

namespace SettlementPlatform.Application.Features.Documents;

public class DocumentService
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public DocumentService(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    public async Task<IReadOnlyList<DocumentDto>> GetForTransactionAsync(Guid transactionId, CancellationToken ct = default)
    {
        if (!await _db.Transactions.AnyAsync(t => t.Id == transactionId, ct))
            throw new NotFoundException(nameof(Transaction), transactionId);

        var docs = await _db.Documents.Include(d => d.UploadedBy)
            .AsNoTracking()
            .Where(d => d.TransactionId == transactionId)
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync(ct);

        return docs.Select(DocumentDto.FromEntity).ToList();
    }

    public async Task<DocumentDto> AddAsync(Guid transactionId, CreateDocumentRequest request, CancellationToken ct = default)
    {
        if (!await _db.Transactions.AnyAsync(t => t.Id == transactionId, ct))
            throw new NotFoundException(nameof(Transaction), transactionId);

        var uploaderId = _currentUser.UserId ?? throw new ValidationException("Authentication required.");

        var doc = new Document
        {
            TransactionId = transactionId,
            FileName = request.FileName.Trim(),
            ContentType = string.IsNullOrWhiteSpace(request.ContentType) ? "application/octet-stream" : request.ContentType,
            Url = request.Url,
            UploadedById = uploaderId
        };

        _db.Documents.Add(doc);
        await _db.SaveChangesAsync(ct);

        return DocumentDto.FromEntity(
            await _db.Documents.Include(d => d.UploadedBy).FirstAsync(d => d.Id == doc.Id, ct));
    }

    public async Task<DocumentDto> UpdateStatusAsync(Guid documentId, UpdateDocumentStatusRequest request, CancellationToken ct = default)
    {
        var doc = await _db.Documents.Include(d => d.UploadedBy)
            .FirstOrDefaultAsync(d => d.Id == documentId, ct)
            ?? throw new NotFoundException(nameof(Document), documentId);

        doc.Status = request.Status;
        doc.UpdatedAt = DateTimeOffset.UtcNow;
        await _db.SaveChangesAsync(ct);

        return DocumentDto.FromEntity(doc);
    }
}
