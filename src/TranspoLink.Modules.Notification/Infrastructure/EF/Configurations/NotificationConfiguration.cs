//using Microsoft.EntityFrameworkCore;
//using Microsoft.EntityFrameworkCore.Metadata.Builders;
//using TranspoLink.Modules.Notification.Domain.Entities;
//using TranspoLink.SharedKernel.Enums; // <-- brings StatusType into scope

//namespace TranspoLink.Modules.Notification.Infrastructure.EF.Configurations
//{
//    public class NotificationConfiguration : IEntityTypeConfiguration<NotificationAlert>
//    {
//        public void Configure(EntityTypeBuilder<NotificationAlert> n)
//        {
//            n.ToTable("Notifications");

//            // If you intend NotificationID to be the PK:
//            n.HasKey(x => x.NotificationID);

//            n.Property(x => x.UserID).IsRequired();
//            n.Property(x => x.EntityID).IsRequired();

//            n.Property(x => x.Message)
//             .HasMaxLength(500)
//             .IsRequired();

//            // Category is already string — no conversion needed
//            n.Property(x => x.Category)
//             .HasMaxLength(100)     // optional but recommended to avoid nvarchar(max)
//             .IsRequired();

//            // Store enum as string
//            n.Property(x => x.Status)
//             .HasConversion<string>()
//             .HasMaxLength(30)      // optional, for string length safety
//             .HasDefaultValue(StatusType.Unread)
//             .IsRequired();

//            n.Property(x => x.CreatedDate)
//             .HasDefaultValueSql("GETUTCDATE()")
//             .ValueGeneratedOnAdd();
//        }
//    }
//}