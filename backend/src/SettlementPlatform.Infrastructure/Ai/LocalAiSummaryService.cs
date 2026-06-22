using System.Globalization;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Application.Features.Ai;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Infrastructure.Ai;

public class LocalAiSummaryService : IAiSummaryService
{
    public Task<TransactionSummaryDto> SummarizeAsync(TransactionSummaryContext c, CancellationToken cancellationToken = default)
    {
        var amount = c.Amount.ToString("C0", CultureInfo.GetCultureInfo("en-US"));
        var parties = c.AgentName is null
            ? $"{c.BuyerName} (buyer) and {c.SellerName} (seller)"
            : $"{c.BuyerName} (buyer), {c.SellerName} (seller), brokered by {c.AgentName}";

        var summary =
            $"Transaction {c.ReferenceCode} concerns \"{c.PropertyTitle}\" in {c.City}, " +
            $"valued at {amount}. The deal is between {parties}. " +
            $"It is currently at the {c.Stage} stage" +
            (c.StageTimeline.Count > 0 ? $", having progressed through: {string.Join(", ", c.StageTimeline)}." : ".") +
            $" {c.VerifiedDocumentCount} of {c.DocumentCount} supporting document(s) have been verified.";

        var insights = new List<string>
        {
            $"Current stage: {c.Stage}" + (TransactionStateMachineIsTerminal(c.Stage) ? " (terminal)" : ""),
            $"Deal value: {amount}",
            DocumentInsight(c)
        };

        if (c.Stage == TransactionStage.Settlement)
            insights.Add("Ready for final settlement — confirm cleared funds before completing.");
        if (c.DocumentCount > 0 && c.VerifiedDocumentCount < c.DocumentCount)
            insights.Add("Outstanding document verification may block progression.");

        var result = new TransactionSummaryDto
        {
            Summary = summary,
            KeyInsights = insights,
            Provider = "Local",
            GeneratedAt = DateTimeOffset.UtcNow
        };

        return Task.FromResult(result);
    }

    private static string DocumentInsight(TransactionSummaryContext c) =>
        c.DocumentCount == 0
            ? "No documents attached yet."
            : $"{c.VerifiedDocumentCount}/{c.DocumentCount} documents verified.";

    private static bool TransactionStateMachineIsTerminal(TransactionStage stage) =>
        stage is TransactionStage.Completed or TransactionStage.Cancelled;
}
