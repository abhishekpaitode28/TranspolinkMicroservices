
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Incident.Domain.Enums;
using IncidentEntity = TranspoLink.Modules.Incident.Domain.Entities.Incident;

namespace TranspoLink.Modules.Incident.Infrastructure.EF.Configurations;

public class IncidentConfiguration : IEntityTypeConfiguration<IncidentEntity>
{
	public void Configure(EntityTypeBuilder<IncidentEntity> builder)
	{
		builder.HasKey(e => e.Id);
		builder.Property(e => e.Id).HasColumnName("IncidentID");

		builder.Property(e => e.Type)
			.IsRequired()
			.HasMaxLength(50)
			.HasConversion<string>();

		builder.Property(e => e.Location).IsRequired().HasMaxLength(200);

		builder.Property(e => e.Status)
			.IsRequired()
			.HasMaxLength(50)
			.HasConversion<string>()
			.HasDefaultValue(IncidentStatus.Open);

		builder.HasMany(i => i.Resolutions)
			   .WithOne(r => r.Incident)
			   .HasForeignKey(r => r.IncidentId)
			   .OnDelete(DeleteBehavior.Restrict);
	}
}

