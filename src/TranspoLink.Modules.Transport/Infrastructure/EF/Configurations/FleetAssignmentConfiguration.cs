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

            // Primary Key (Inherited from BaseEntity)
            builder.HasKey(a => a.Id);

            // Explicitly configure Foreign Keys as Guid
            // This prevents the 'int vs uniqueidentifier' clash
            builder.Property(a => a.FleetID)
                   .IsRequired();

            builder.Property(a => a.ScheduleID)
                   .IsRequired();

            // Relationship with Fleet
            builder.HasOne(a => a.Fleet)
                   .WithMany(f => f.FleetAssignments)
                   .HasForeignKey(a => a.FleetID)
                   .OnDelete(DeleteBehavior.Cascade); // If a vehicle is removed, its assignment is removed

            // Relationship with Schedule
            builder.HasOne(a => a.Schedule)
                   .WithMany(s => s.FleetAssignments)
                   .HasForeignKey(a => a.ScheduleID)
                   .OnDelete(DeleteBehavior.Cascade); // If a schedule is removed, the assignment is removed
        }
    }
}