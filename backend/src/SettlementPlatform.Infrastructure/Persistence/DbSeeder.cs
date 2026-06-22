using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using SettlementPlatform.Application.Common.Interfaces;
using SettlementPlatform.Domain.Entities;
using SettlementPlatform.Domain.Enums;

namespace SettlementPlatform.Infrastructure.Persistence;

public static class DbSeeder
{
    public const string DefaultPassword = "Password123!";

    public static async Task SeedAsync(IServiceProvider services, CancellationToken ct = default)
    {
        using var scope = services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        var hasher = scope.ServiceProvider.GetRequiredService<IPasswordHasher>();

        await db.Database.EnsureCreatedAsync(ct);

        await SeedRolesAsync(db, ct);
        await SeedUsersAsync(db, hasher, ct);
        await SeedPropertiesAsync(db, ct);
    }

    private static async Task SeedRolesAsync(AppDbContext db, CancellationToken ct)
    {
        foreach (var name in RoleNames.All)
        {
            if (!await db.Roles.AnyAsync(r => r.Name == name, ct))
                db.Roles.Add(new Role { Name = name, Description = $"{name} role" });
        }
        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedUsersAsync(AppDbContext db, IPasswordHasher hasher, CancellationToken ct)
    {
        if (await db.Users.AnyAsync(ct)) return;

        var roles = await db.Roles.ToDictionaryAsync(r => r.Name, ct);

        User Make(string email, string name, string role)
        {
            var (hash, salt) = hasher.Hash(DefaultPassword);
            return new User
            {
                Email = email,
                FullName = name,
                PasswordHash = hash,
                PasswordSalt = salt,
                RoleId = roles[role].Id
            };
        }

        db.Users.AddRange(
            Make("admin@settlement.local", "System Admin", RoleNames.Admin),
            Make("agent@settlement.local", "Alex Agent", RoleNames.Agent),
            Make("seller@settlement.local", "Sarah Seller", RoleNames.Seller),
            Make("buyer@settlement.local", "Bob Buyer", RoleNames.Buyer));

        await db.SaveChangesAsync(ct);
    }

    private static async Task SeedPropertiesAsync(AppDbContext db, CancellationToken ct)
    {
        if (await db.Properties.AnyAsync(ct)) return;

        var seller = await db.Users.FirstAsync(u => u.Email == "seller@settlement.local", ct);

        db.Properties.AddRange(
            new Property
            {
                Title = "Riverside Apartment 4B",
                Description = "Modern 2-bedroom apartment with river views.",
                Address = "4B Riverside Quay",
                City = "London",
                Price = 575_000m,
                Status = PropertyStatus.Available,
                OwnerId = seller.Id
            },
            new Property
            {
                Title = "Maple Street Townhouse",
                Description = "Three-storey family townhouse with garden.",
                Address = "12 Maple Street",
                City = "Manchester",
                Price = 410_000m,
                Status = PropertyStatus.Available,
                OwnerId = seller.Id
            });

        await db.SaveChangesAsync(ct);
    }
}
