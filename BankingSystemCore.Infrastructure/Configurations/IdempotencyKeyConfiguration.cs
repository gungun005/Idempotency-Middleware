using BankingSystemCore.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using System;
using System.Collections.Generic;
using System.Text;

namespace BankingSystemCore.Infrastructure.Configurations
{
    public class IdempotencyKeyConfiguration : IEntityTypeConfiguration<IdempotencyKey>
    {
        public void Configure(EntityTypeBuilder<IdempotencyKey> builder)
        {
            builder.ToTable("IdempotencyKeys");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.Key)
                   .IsRequired()
                   .HasMaxLength(100);

            builder.HasIndex(x => x.Key)
                   .IsUnique();

            builder.Property(x => x.RequestHash)
                   .IsRequired()
                   .HasMaxLength(500);

            builder.Property(x => x.ResponseJson)
                   .HasColumnType("nvarchar(max)");

            builder.Property(x => x.StatusCode);

            builder.Property(x => x.CreatedAt)
                   .IsRequired();
        }
    }
}
