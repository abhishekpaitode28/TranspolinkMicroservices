using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Notification.Domain.Entities;

namespace TranspoLink.Modules.Notification.Infrastructure.EF.Configurations
{
    public class NotificationConfiguration : IEntityTypeConfiguration<NotificationAlert>
    {
        public void Configure(EntityTypeBuilder<NotificationAlert> builder)
        {
            builder.ToTable("Notifications");
            builder.HasKey(n => n.Id);
            builder.HasIndex(n => n.NotificationID).IsUnique();
            builder.Property(n => n.NotificationID).IsRequired();
            builder.Property(n => n.UserID).IsRequired();
            builder.Property(n => n.EntityID).IsRequired();
            builder.Property(n => n.Message).IsRequired().HasMaxLength(500);
            builder.Property(n => n.Category).IsRequired().HasMaxLength(50);
            builder.Property(n => n.Status).IsRequired().HasConversion<string>().HasMaxLength(20);
            builder.Property(n => n.CreatedDate).IsRequired();
        }
    }
}