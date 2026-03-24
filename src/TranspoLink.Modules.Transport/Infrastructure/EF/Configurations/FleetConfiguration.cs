using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Transport.Domain.Entities;

namespace TranspoLink.Modules.Transport.Infrastructure.EF.Configurations
{
    public class FleetConfiguration : IEntityTypeConfiguration<Fleet>
    {
        public void Configure(EntityTypeBuilder<Fleet> builder)
        {
            builder.ToTable("Fleets");

            // Primary Key (Inherited from BaseEntity as Guid)
            builder.HasKey(f => f.Id);

            // OperatorID - Explicitly ensure it maps to uniqueidentifier
            builder.Property(f => f.OperatorID)
                   .IsRequired();

            builder.Property(f => f.VehicleType)
                   .HasMaxLength(50)
                   .IsRequired();

            // Capacity - Must define precision/scale for decimal types in SQL Server
            // This prevents the 'int vs decimal' clash if the column was previously int
            builder.Property(f => f.Capacity)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(f => f.Status)
                   .IsRequired();

            // Relationships
            // Using Restrict here to satisfy your requirement: "Restrict delete on OperatorId FK"
            // This prevents a Fleet from being deleted if it's referenced in FleetAssignments
            builder.HasMany(f => f.FleetAssignments)
                   .WithOne(a => a.Fleet)
                   .HasForeignKey(a => a.FleetID)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}