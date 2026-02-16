using BankingSystemCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystemCore.Infrastructure.Configurations
{
    public class AuditLogConfiguration : IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.ToTable("AuditLogs");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Action)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.Property(x => x.OldValue)
                   .HasColumnType("nvarchar(max)");

            builder.Property(x => x.NewValue)
                   .HasColumnType("nvarchar(max)");

            builder.Property(x => x.CreatedAt)
                   .IsRequired();

            builder.HasOne(x => x.Transaction)
                   .WithMany()
                   .HasForeignKey(x => x.TransactionId)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
