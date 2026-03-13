using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Reporting.Domain.Entities;

namespace TranspoLink.Modules.Reporting.Infrastructure.EF.Configurations
{
    public class ReportConfiguration : IEntityTypeConfiguration<Report>
    {
        public void Configure(EntityTypeBuilder<Report> builder)
        {
            builder.HasKey(r => r.Id);

            builder.Property(r => r.Scope)
                .IsRequired()
                .HasMaxLength(50);

            builder.Property(r => r.Metrics)
                .IsRequired();

            // Index for faster performance when filtering by date
            builder.HasIndex(r => r.GeneratedDate);
        }
    }
}
