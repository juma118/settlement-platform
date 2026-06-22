namespace SettlementPlatform.Infrastructure.Ai;

public class AiOptions
{
    public const string SectionName = "Ai";

    public string Provider { get; set; } = "Local";

    public string? ApiKey { get; set; }
    public string? Model { get; set; }
}
