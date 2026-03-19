using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Identity.Domain.Entities;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Configurations
{
   public class AuditLogConfiguration:IEntityTypeConfiguration<AuditLog>
    {
        public void Configure(EntityTypeBuilder<AuditLog> builder)
        {
            builder.HasKey(a => a.Id);

            builder.Property(a => a.Action)
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(a => a.Resource)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(a => a.Detail)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.Property(a => a.IpAddress)
                .HasMaxLength(45)
                .IsRequired(false);

            builder.Property(a => a.Timestamp)
                .IsRequired();

            // No FK to Users — audit logs survive user deletion
            builder.HasIndex(a => a.UserId);
            builder.HasIndex(a => a.Timestamp);
        }
    }
}
