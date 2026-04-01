using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Transport.Domain.Entities;

namespace TranspoLink.Modules.Transport.Infrastructure.EF.Configurations
{
    public class FleetAssignmentConfiguration : IEntityTypeConfiguration<FleetAssignment>
    {
        public void Configure(EntityTypeBuilder<FleetAssignment> builder)
        {
            builder.ToTable("FleetAssignments");

            
            builder.HasKey(a => a.Id);


            builder.Property(a => a.FleetID)
                   .IsRequired();

            builder.Property(a => a.ScheduleID)
                   .IsRequired();

        
            builder.HasOne(a => a.Fleet)
                   .WithMany(f => f.FleetAssignments)
                   .HasForeignKey(a => a.FleetID)
                   .OnDelete(DeleteBehavior.Cascade);

            // Relationship with Schedule
            builder.HasOne(a => a.Schedule)
                   .WithMany(s => s.FleetAssignments)
                   .HasForeignKey(a => a.ScheduleID)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}