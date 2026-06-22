namespace SettlementPlatform.Domain.Enums;

public enum TransactionStage
{
    Draft = 0,
    Verification = 1,
    Payment = 2,
    Settlement = 3,
    Completed = 4,
    Cancelled = 5
}
