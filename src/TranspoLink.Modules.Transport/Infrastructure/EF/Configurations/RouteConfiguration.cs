using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Transport.Domain.Entities;

namespace TranspoLink.Modules.Transport.Infrastructure.EF.Configurations
{
    public class RouteConfiguration : IEntityTypeConfiguration<TransportRoute>
    {
        public void Configure(EntityTypeBuilder<TransportRoute> builder)
        {
            builder.ToTable("TransportRoutes");

           
            builder.HasKey(r => r.Id);

        
            builder.Property(r => r.OperatorID)
                   .IsRequired();

            builder.Property(r => r.Type)
                   .HasMaxLength(50);

            builder.Property(r => r.StartPoint)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(r => r.Endpoint)
                   .HasMaxLength(150)
                   .IsRequired();

            builder.Property(r => r.Status)
                   .IsRequired();


            builder.HasMany(r => r.Schedules)
                   .WithOne(s => s.Route)
                   .HasForeignKey(s => s.TransportID)
                   .OnDelete(DeleteBehavior.Cascade);
        }
    }
}