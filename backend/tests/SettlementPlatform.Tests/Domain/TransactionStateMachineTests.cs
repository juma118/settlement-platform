using SettlementPlatform.Domain.Enums;
using SettlementPlatform.Domain.Services;
using Xunit;

namespace SettlementPlatform.Tests.Domain;

public class TransactionStateMachineTests
{
    [Theory]
    [InlineData(TransactionStage.Draft, TransactionStage.Verification)]
    [InlineData(TransactionStage.Verification, TransactionStage.Payment)]
    [InlineData(TransactionStage.Payment, TransactionStage.Settlement)]
    [InlineData(TransactionStage.Settlement, TransactionStage.Completed)]
    [InlineData(TransactionStage.Draft, TransactionStage.Cancelled)]
    [InlineData(TransactionStage.Payment, TransactionStage.Cancelled)]
    public void CanTransition_AllowsValidMoves(TransactionStage from, TransactionStage to)
    {
        Assert.True(TransactionStateMachine.CanTransition(from, to));
    }

    [Theory]
    [InlineData(TransactionStage.Draft, TransactionStage.Payment)]
    [InlineData(TransactionStage.Draft, TransactionStage.Completed)]
    [InlineData(TransactionStage.Verification, TransactionStage.Settlement)]
    [InlineData(TransactionStage.Completed, TransactionStage.Cancelled)]
    [InlineData(TransactionStage.Completed, TransactionStage.Draft)]
    [InlineData(TransactionStage.Cancelled, TransactionStage.Draft)]
    public void CanTransition_RejectsInvalidMoves(TransactionStage from, TransactionStage to)
    {
        Assert.False(TransactionStateMachine.CanTransition(from, to));
    }

    [Theory]
    [InlineData(TransactionStage.Completed)]
    [InlineData(TransactionStage.Cancelled)]
    public void IsTerminal_TrueForEndStates(TransactionStage stage)
    {
        Assert.True(TransactionStateMachine.IsTerminal(stage));
        Assert.Empty(TransactionStateMachine.NextStages(stage));
    }

    [Fact]
    public void NextStages_FromDraft_AreVerificationAndCancelled()
    {
        var next = TransactionStateMachine.NextStages(TransactionStage.Draft);
        Assert.Contains(TransactionStage.Verification, next);
        Assert.Contains(TransactionStage.Cancelled, next);
        Assert.Equal(2, next.Count);
    }
}
