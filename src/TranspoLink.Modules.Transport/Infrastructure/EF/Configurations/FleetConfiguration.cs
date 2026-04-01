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

        
            builder.HasKey(f => f.Id);

  
            builder.Property(f => f.OperatorID)
                   .IsRequired();

            builder.Property(f => f.VehicleType)
                   .HasMaxLength(50)
                   .IsRequired();


            builder.Property(f => f.Capacity)
                   .HasColumnType("decimal(18,2)")
                   .IsRequired();

            builder.Property(f => f.Status)
                   .IsRequired();


            builder.HasMany(f => f.FleetAssignments)
                   .WithOne(a => a.Fleet)
                   .HasForeignKey(a => a.FleetID)
                   .OnDelete(DeleteBehavior.Restrict);
        }
    }
}