namespace SettlementPlatform.Infrastructure.Security;

public class JwtOptions
{
    public const string SectionName = "Jwt";

    public string Issuer { get; set; } = "SettlementPlatform";
    public string Audience { get; set; } = "SettlementPlatform.Client";

    public string SigningKey { get; set; } = "dev-only-super-secret-signing-key-change-me-please-32+chars";

    public int ExpiryMinutes { get; set; } = 120;
}
