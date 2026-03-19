using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Identity.Domain.Entities;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Configurations
{
    public class RefreshTokenConfiguration:IEntityTypeConfiguration<RefreshToken>
    {
        public void Configure(EntityTypeBuilder<RefreshToken> builder)
        {
            builder.HasKey(rt => rt.Id);
            builder.Property(rt => rt.Token)
                .IsRequired()
                .HasMaxLength(500);
            builder.Property(rt => rt.CreatedByIp)
                .IsRequired()
                .HasMaxLength(45);

            builder.HasOne(rt => rt.User)
                .WithMany(u => u.RefreshTokens)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.Property(rt => rt.RevokedReason)
                .HasMaxLength(500)
                .IsRequired(false);

            builder.HasIndex(rt=> rt.Token)
                .IsUnique();
            builder.HasIndex(rt =>
            new
            {
                rt.UserId,
                rt.IsRevoked
            }
            );
        }
    }
}
