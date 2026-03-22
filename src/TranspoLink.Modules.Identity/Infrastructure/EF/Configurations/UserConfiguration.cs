using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Identity.Domain.Entities;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Configurations
{
    public class UserConfiguration:IEntityTypeConfiguration<ApplicationUser>
    {
        public void Configure(EntityTypeBuilder<ApplicationUser> builder)
        {
            builder.Property(u => u.FullName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(u=> u.Role)
                .HasConversion<string>()
                .HasMaxLength(30)
                .IsRequired();

            builder.Property(u=>u.isActive)
                .HasDefaultValue(true)
                .IsRequired();

            builder.Property(u => u.CreatedAt)
                .IsRequired();

            builder.HasMany(u => u.RefreshTokens)
                .WithOne(rt => rt.User)
                .HasForeignKey(rt => rt.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            builder.HasIndex(u=>u.Email).IsUnique();

        }
    }
}
