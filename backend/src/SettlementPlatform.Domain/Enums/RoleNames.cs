namespace SettlementPlatform.Domain.Enums;

public static class RoleNames
{
    public const string Admin = "Admin";
    public const string Agent = "Agent";
    public const string Buyer = "Buyer";
    public const string Seller = "Seller";

    public static readonly IReadOnlyList<string> All = new[] { Admin, Agent, Buyer, Seller };
}
