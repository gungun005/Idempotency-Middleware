using BankingSystemCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystemCore.Infrastructure.Configurations
{
    public class AccountConfiguration : IEntityTypeConfiguration<Account>
    {
        public void Configure(EntityTypeBuilder<Account> builder)
        {
            builder.ToTable("Accounts");

            builder.HasKey(x => x.Id);

            builder.HasQueryFilter(x => x.IsActive);

            builder.Property(x => x.AccountNumber)
                   .IsRequired()
                   .HasMaxLength(20);

            builder.HasIndex(x => x.AccountNumber)
                   .IsUnique();

            builder.Property(x => x.Balance)
                   .HasPrecision(18, 2);

            builder.Property(x => x.RowVersion)
                   .IsRowVersion();

            builder.HasOne(x => x.User)
                   .WithMany(u => u.Accounts)
                   .HasForeignKey(x => x.UserId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }

}
