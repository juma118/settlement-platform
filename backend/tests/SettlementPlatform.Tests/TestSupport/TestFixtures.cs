using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;
using SettlementPlatform.Infrastructure.Persistence;

namespace SettlementPlatform.Tests.TestSupport;

public class FakeCurrentUser : ICurrentUser
{
    public Guid? UserId { get; set; }
    public string? Email { get; set; }
    public string? Role { get; set; }
    public bool IsAuthenticated => UserId.HasValue;
}

public sealed class TestDb : IDisposable
{
    private readonly SqliteConnection _connection;

    public AppDbContext Context { get; }
    public User Seller { get; }
    public User Buyer { get; }
    public User Agent { get; }
    public Property Property { get; }

    public TestDb()
    {
        _connection = new SqliteConnection("DataSource=:memory:");
        _connection.Open();

        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseSqlite(_connection)
            .Options;

        Context = new AppDbContext(options);
        Context.Database.EnsureCreated();

        var sellerRole = new Role { Name = RoleNames.Seller };
        var buyerRole = new Role { Name = RoleNames.Buyer };
        var agentRole = new Role { Name = RoleNames.Agent };
        Context.Roles.AddRange(sellerRole, buyerRole, agentRole);

        Seller = new User { Email = "seller@test.local", FullName = "Test Seller", PasswordHash = "x", PasswordSalt = "x", Role = sellerRole };
        Buyer = new User { Email = "buyer@test.local", FullName = "Test Buyer", PasswordHash = "x", PasswordSalt = "x", Role = buyerRole };
        Agent = new User { Email = "agent@test.local", FullName = "Test Agent", PasswordHash = "x", PasswordSalt = "x", Role = agentRole };
        Context.Users.AddRange(Seller, Buyer, Agent);

        Property = new Property
        {
            Title = "Test Villa",
            Address = "1 Test Way",
            City = "Testville",
            Price = 100_000m,
            Status = PropertyStatus.Available,
            Owner = Seller
        };
        Context.Properties.Add(Property);
        Context.SaveChanges();
    }

    public void Dispose()
    {
        Context.Dispose();
        _connection.Dispose();
    }
}
