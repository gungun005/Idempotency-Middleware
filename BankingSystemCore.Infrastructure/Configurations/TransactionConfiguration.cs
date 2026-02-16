using BankingSystemCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystemCore.Infrastructure.Configurations
{
    public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
    {
        public void Configure(EntityTypeBuilder<Transaction> builder)
        {
            builder.ToTable("Transactions");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Amount)
                   .HasPrecision(18, 2);

            builder.Property(x => x.BalanceBefore)
                   .HasPrecision(18, 2);

            builder.Property(x => x.BalanceAfter)
                   .HasPrecision(18, 2);

            builder.HasIndex(x => x.TransactionReference)
                   .IsUnique();

            builder.HasOne(x => x.Account)
                   .WithMany(a => a.Transactions)
                   .HasForeignKey(x => x.AccountId);

            builder.HasOne(x => x.ReversedTransaction)
                   .WithMany()
                   .HasForeignKey(x => x.ReversedTransactionId)
                   .OnDelete(DeleteBehavior.Restrict);
            builder.Property(x => x.TransactionType)
                   .HasConversion<string>()
                   .IsRequired()
                   .HasMaxLength(20);

            builder.Property(x => x.Status)
                   .HasConversion<string>()
                   .IsRequired()
                   .HasMaxLength(20);

        }
    }

}
