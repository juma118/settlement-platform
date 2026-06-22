using Microsoft.EntityFrameworkCore;
using SettlementPlatform.Application.Common.Exceptions;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;
using SettlementPlatform.Domain.Services;

namespace SettlementPlatform.Application.Features.Transactions;

public class TransactionService
{
    private readonly IAppDbContext _db;
    private readonly ICurrentUser _currentUser;

    public TransactionService(IAppDbContext db, ICurrentUser currentUser)
    {
        _db = db;
        _currentUser = currentUser;
    }

    private IQueryable<Transaction> BaseQuery() => _db.Transactions
        .Include(t => t.Property)
        .Include(t => t.Buyer)
        .Include(t => t.Seller)
        .Include(t => t.Agent)
        .Include(t => t.StageHistory).ThenInclude(h => h.ChangedBy);

    public async Task<IReadOnlyList<TransactionDto>> GetAllAsync(TransactionStage? stage, CancellationToken ct = default)
    {
        var query = BaseQuery().AsNoTracking().AsQueryable();
        if (stage.HasValue)
            query = query.Where(t => t.Stage == stage.Value);

        var items = await query.OrderByDescending(t => t.CreatedAt).ToListAsync(ct);
        return items.Select(TransactionMapping.ToDto).ToList();
    }

    public async Task<TransactionDto> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        var tx = await BaseQuery().AsNoTracking().FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException(nameof(Transaction), id);
        return TransactionMapping.ToDto(tx);
    }

    public async Task<TransactionDto> CreateAsync(CreateTransactionRequest request, CancellationToken ct = default)
    {
        var property = await _db.Properties.FirstOrDefaultAsync(p => p.Id == request.PropertyId, ct)
            ?? throw new NotFoundException(nameof(Property), request.PropertyId);

        if (!await _db.Users.AnyAsync(u => u.Id == request.BuyerId, ct))
            throw new NotFoundException("Buyer", request.BuyerId);

        if (request.BuyerId == property.OwnerId)
            throw new ValidationException("Buyer and seller cannot be the same user.");

        if (request.AgentId.HasValue && !await _db.Users.AnyAsync(u => u.Id == request.AgentId.Value, ct))
            throw new NotFoundException("Agent", request.AgentId.Value);

        var tx = new Transaction
        {
            ReferenceCode = await GenerateReferenceCodeAsync(ct),
            PropertyId = property.Id,
            BuyerId = request.BuyerId,
            SellerId = property.OwnerId,
            AgentId = request.AgentId,
            Amount = request.Amount > 0 ? request.Amount : property.Price,
            Stage = TransactionStage.Draft,
            Notes = request.Notes
        };

        _db.Transactions.Add(tx);
        property.Status = PropertyStatus.Pending;

        _db.AuditLogs.Add(new AuditLog
        {
            Action = "CreateTransaction",
            EntityName = nameof(Transaction),
            EntityId = tx.Id.ToString(),
            UserId = _currentUser.UserId,
            Details = $"Created {tx.ReferenceCode} in Draft"
        });

        await _db.SaveChangesAsync(ct);
        return await GetByIdAsync(tx.Id, ct);
    }

    public async Task<TransactionDto> AdvanceStageAsync(Guid id, AdvanceStageRequest request, CancellationToken ct = default)
    {
        var tx = await _db.Transactions
            .Include(t => t.Property)
            .FirstOrDefaultAsync(t => t.Id == id, ct)
            ?? throw new NotFoundException(nameof(Transaction), id);

        if (!TransactionStateMachine.CanTransition(tx.Stage, request.TargetStage))
        {
            var allowed = string.Join(", ", TransactionStateMachine.NextStages(tx.Stage));
            throw new ConflictException(
                $"Cannot move transaction from {tx.Stage} to {request.TargetStage}. " +
                (string.IsNullOrEmpty(allowed) ? "This stage is terminal." : $"Allowed next stages: {allowed}."));
        }

        var actingUserId = _currentUser.UserId ?? tx.SellerId;
        var from = tx.Stage;
        tx.Stage = request.TargetStage;
        tx.UpdatedAt = DateTimeOffset.UtcNow;

        tx.StageHistory.Add(new TransactionStageHistory
        {
            TransactionId = tx.Id,
            FromStage = from,
            ToStage = request.TargetStage,
            ChangedById = actingUserId,
            Comment = request.Comment
        });

        if (request.TargetStage == TransactionStage.Completed)
            tx.Property.Status = PropertyStatus.Sold;
        else if (request.TargetStage == TransactionStage.Cancelled)
            tx.Property.Status = PropertyStatus.Available;

        _db.AuditLogs.Add(new AuditLog
        {
            Action = "AdvanceStage",
            EntityName = nameof(Transaction),
            EntityId = tx.Id.ToString(),
            UserId = _currentUser.UserId,
            Details = $"{from} -> {request.TargetStage}"
        });

        await _db.SaveChangesAsync(ct);
        return await GetByIdAsync(tx.Id, ct);
    }

    private async Task<string> GenerateReferenceCodeAsync(CancellationToken ct)
    {
        var year = CreatedYear();
        var countThisYear = await _db.Transactions
            .CountAsync(t => t.ReferenceCode.StartsWith($"TX-{year}-"), ct);
        return $"TX-{year}-{(countThisYear + 1):D6}";
    }

    private static int CreatedYear() => DateTimeOffset.UtcNow.Year;
}
