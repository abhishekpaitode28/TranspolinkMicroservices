// Cascade delete on RouteId FK
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Transport.Domain.Entities;
namespace TranspoLink.Modules.Transport.Infrastructure.EF.Configurations
{
    public class ScheduleConfiguration : IEntityTypeConfiguration<Schedule>
    {
        public void Configure(EntityTypeBuilder<Schedule> builder)
        {
            builder.ToTable("Schedules");
            builder.HasKey(s => s.Id);
            builder.Property(s => s.TransportID)
                   .IsRequired();
            builder.Property(s => s.DepartureTime)
                   .IsRequired();
            builder.Property(s => s.ArrivalTime)
                   .IsRequired();
            builder.Property(s => s.Status)
                   .IsRequired();
            // Configure the relationship with TransportRoute
            builder.HasOne(s => s.Route)
                   .WithMany(r => r.Schedules)
                   .HasForeignKey(s => s.TransportID)
                   .OnDelete(DeleteBehavior.Cascade); // Cascade delete on RouteId FK
        }
    }
}


