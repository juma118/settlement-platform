using Microsoft.EntityFrameworkCore;
using SettlementPlatform.Domain.Entities;

namespace SettlementPlatform.Application.Common.Interfaces;

public interface IAppDbContext
{
    DbSet<User> Users { get; }
    DbSet<Role> Roles { get; }
    DbSet<Property> Properties { get; }
    DbSet<Transaction> Transactions { get; }
    DbSet<TransactionStageHistory> TransactionStageHistory { get; }
    DbSet<Document> Documents { get; }
    DbSet<AuditLog> AuditLogs { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
}
