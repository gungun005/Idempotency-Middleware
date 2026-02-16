using BankingSystemCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace BankingSystemCore.Infrastructure.Contexts
{
    public class BankingDbContext : DbContext
    {
        public BankingDbContext(DbContextOptions<BankingDbContext> options)
            : base(options) { }

        public DbSet<User> Users { get; set; }
        public DbSet<Account> Accounts { get; set; }
        public DbSet<Domain.Entities.Transaction> Transactions { get; set; }
        public DbSet<AuditLog> AuditLogs { get; set; }
        public DbSet<IdempotencyKey> IdempotencyKeys { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(BankingDbContext).Assembly);

            modelBuilder.Entity<IdempotencyKey>()
                .HasIndex(i => i.Key)
                .IsUnique();

            modelBuilder.Entity<Account>()
       .HasQueryFilter(a => !a.IsDeleted);

            // Apply matching filter on Transaction
            modelBuilder.Entity<Transaction>()
                .HasQueryFilter(t => !t.Account.IsDeleted);
        }
    }
}