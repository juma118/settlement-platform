using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SettlementPlatform.Domain.Entities;

namespace SettlementPlatform.Infrastructure.Persistence.Configurations;

public class RoleConfiguration : IEntityTypeConfiguration<Role>
{
    public void Configure(EntityTypeBuilder<Role> builder)
    {
        builder.Property(r => r.Name).IsRequired().HasMaxLength(50);
        builder.HasIndex(r => r.Name).IsUnique();
        builder.Property(r => r.Description).HasMaxLength(250);
    }
}

public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.Property(u => u.Email).IsRequired().HasMaxLength(256);
        builder.HasIndex(u => u.Email).IsUnique();
        builder.Property(u => u.FullName).IsRequired().HasMaxLength(150);
        builder.Property(u => u.PasswordHash).IsRequired();
        builder.Property(u => u.PasswordSalt).IsRequired();

        builder.HasOne(u => u.Role)
            .WithMany(r => r.Users)
            .HasForeignKey(u => u.RoleId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class PropertyConfiguration : IEntityTypeConfiguration<Property>
{
    public void Configure(EntityTypeBuilder<Property> builder)
    {
        builder.Property(p => p.Title).IsRequired().HasMaxLength(200);
        builder.Property(p => p.Address).IsRequired().HasMaxLength(300);
        builder.Property(p => p.City).IsRequired().HasMaxLength(100);
        builder.Property(p => p.Price).HasColumnType("decimal(18,2)");
        builder.Property(p => p.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(p => p.Owner)
            .WithMany()
            .HasForeignKey(p => p.OwnerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.Property(t => t.ReferenceCode).IsRequired().HasMaxLength(30);
        builder.HasIndex(t => t.ReferenceCode).IsUnique();
        builder.Property(t => t.Amount).HasColumnType("decimal(18,2)");
        builder.Property(t => t.Stage).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(t => t.Property)
            .WithMany(p => p.Transactions)
            .HasForeignKey(t => t.PropertyId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasOne(t => t.Buyer).WithMany()
            .HasForeignKey(t => t.BuyerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.Seller).WithMany()
            .HasForeignKey(t => t.SellerId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.Agent).WithMany()
            .HasForeignKey(t => t.AgentId).OnDelete(DeleteBehavior.Restrict);
    }
}

public class TransactionStageHistoryConfiguration : IEntityTypeConfiguration<TransactionStageHistory>
{
    public void Configure(EntityTypeBuilder<TransactionStageHistory> builder)
    {
        builder.Property(h => h.FromStage).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.ToStage).HasConversion<string>().HasMaxLength(20);
        builder.Property(h => h.Comment).HasMaxLength(500);

        builder.HasOne(h => h.Transaction)
            .WithMany(t => t.StageHistory)
            .HasForeignKey(h => h.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(h => h.ChangedBy).WithMany()
            .HasForeignKey(h => h.ChangedById).OnDelete(DeleteBehavior.Restrict);
    }
}

public class DocumentConfiguration : IEntityTypeConfiguration<Document>
{
    public void Configure(EntityTypeBuilder<Document> builder)
    {
        builder.Property(d => d.FileName).IsRequired().HasMaxLength(260);
        builder.Property(d => d.ContentType).HasMaxLength(120);
        builder.Property(d => d.Url).IsRequired().HasMaxLength(1000);
        builder.Property(d => d.Status).HasConversion<string>().HasMaxLength(20);

        builder.HasOne(d => d.Transaction)
            .WithMany(t => t.Documents)
            .HasForeignKey(d => d.TransactionId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(d => d.UploadedBy).WithMany()
            .HasForeignKey(d => d.UploadedById).OnDelete(DeleteBehavior.Restrict);
    }
}

public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
{
    public void Configure(EntityTypeBuilder<AuditLog> builder)
    {
        builder.Property(a => a.Action).IsRequired().HasMaxLength(80);
        builder.Property(a => a.EntityName).IsRequired().HasMaxLength(80);
        builder.Property(a => a.EntityId).HasMaxLength(80);
        builder.Property(a => a.Details).HasMaxLength(1000);
    }
}
