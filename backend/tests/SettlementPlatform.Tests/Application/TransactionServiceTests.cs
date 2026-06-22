using SettlementPlatform.Application.Common.Exceptions;
using SettlementPlatform.Application.Features.Transactions;
using SettlementPlatform.Domain.Enums;
using SettlementPlatform.Tests.TestSupport;
using Xunit;

namespace SettlementPlatform.Tests.Application;

public class TransactionServiceTests
{
    private static TransactionService NewService(TestDb db, Guid actingUserId) =>
        new(db.Context, new FakeCurrentUser { UserId = actingUserId, Role = RoleNames.Agent });

    [Fact]
    public async Task CreateAsync_StartsInDraft_AndMarksPropertyPending()
    {
        using var db = new TestDb();
        var service = NewService(db, db.Buyer.Id);

        var dto = await service.CreateAsync(new CreateTransactionRequest
        {
            PropertyId = db.Property.Id,
            BuyerId = db.Buyer.Id,
            Amount = 0
        });

        Assert.Equal(TransactionStage.Draft, dto.Stage);
        Assert.StartsWith("TX-", dto.ReferenceCode);
        Assert.Equal(db.Property.Price, dto.Amount); // 0 falls back to listing price
        Assert.Equal(db.Seller.Id, dto.SellerId);
        Assert.Equal(PropertyStatus.Pending, db.Context.Properties.Single().Status);
    }

    [Fact]
    public async Task CreateAsync_RejectsBuyerEqualToSeller()
    {
        using var db = new TestDb();
        var service = NewService(db, db.Seller.Id);

        await Assert.ThrowsAsync<ValidationException>(() => service.CreateAsync(new CreateTransactionRequest
        {
            PropertyId = db.Property.Id,
            BuyerId = db.Seller.Id, // same as property owner
            Amount = 0
        }));
    }

    [Fact]
    public async Task AdvanceStage_ValidTransition_RecordsHistory()
    {
        using var db = new TestDb();
        var service = NewService(db, db.Agent.Id);
        var tx = await service.CreateAsync(new CreateTransactionRequest { PropertyId = db.Property.Id, BuyerId = db.Buyer.Id });

        var updated = await service.AdvanceStageAsync(tx.Id, new AdvanceStageRequest
        {
            TargetStage = TransactionStage.Verification,
            Comment = "verified"
        });

        Assert.Equal(TransactionStage.Verification, updated.Stage);
        Assert.Single(updated.History);
        Assert.Equal(TransactionStage.Draft, updated.History[0].FromStage);
        Assert.Equal(TransactionStage.Verification, updated.History[0].ToStage);
    }

    [Fact]
    public async Task AdvanceStage_IllegalJump_ThrowsConflict()
    {
        using var db = new TestDb();
        var service = NewService(db, db.Agent.Id);
        var tx = await service.CreateAsync(new CreateTransactionRequest { PropertyId = db.Property.Id, BuyerId = db.Buyer.Id });

        await Assert.ThrowsAsync<ConflictException>(() => service.AdvanceStageAsync(tx.Id, new AdvanceStageRequest
        {
            TargetStage = TransactionStage.Settlement // skips Verification + Payment
        }));
    }

    [Fact]
    public async Task AdvanceStage_ToCompleted_MarksPropertySold()
    {
        using var db = new TestDb();
        var service = NewService(db, db.Agent.Id);
        var tx = await service.CreateAsync(new CreateTransactionRequest { PropertyId = db.Property.Id, BuyerId = db.Buyer.Id });

        foreach (var stage in new[] { TransactionStage.Verification, TransactionStage.Payment, TransactionStage.Settlement, TransactionStage.Completed })
            await service.AdvanceStageAsync(tx.Id, new AdvanceStageRequest { TargetStage = stage });

        var final = await service.GetByIdAsync(tx.Id);
        Assert.Equal(TransactionStage.Completed, final.Stage);
        Assert.Empty(final.AllowedNextStages);
        Assert.Equal(PropertyStatus.Sold, db.Context.Properties.Single().Status);
    }
}
