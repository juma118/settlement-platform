using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Domain.Services;

public static class TransactionStateMachine
{
    private static readonly IReadOnlyDictionary<TransactionStage, TransactionStage[]> Allowed =
        new Dictionary<TransactionStage, TransactionStage[]>
        {
            [TransactionStage.Draft] = new[] { TransactionStage.Verification, TransactionStage.Cancelled },
            [TransactionStage.Verification] = new[] { TransactionStage.Payment, TransactionStage.Cancelled },
            [TransactionStage.Payment] = new[] { TransactionStage.Settlement, TransactionStage.Cancelled },
            [TransactionStage.Settlement] = new[] { TransactionStage.Completed, TransactionStage.Cancelled },
            [TransactionStage.Completed] = Array.Empty<TransactionStage>(),
            [TransactionStage.Cancelled] = Array.Empty<TransactionStage>()
        };

    public static IReadOnlyCollection<TransactionStage> NextStages(TransactionStage current) =>
        Allowed.TryGetValue(current, out var next) ? next : Array.Empty<TransactionStage>();

    public static bool CanTransition(TransactionStage from, TransactionStage to) =>
        NextStages(from).Contains(to);

    public static bool IsTerminal(TransactionStage stage) => NextStages(stage).Count == 0;
}
