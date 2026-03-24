using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using TranspoLink.Modules.Incident.Domain.Enums;
using ResolutionEntity = TranspoLink.Modules.Incident.Domain.Entities.Resolution;

namespace TranspoLink.Modules.Incident.Infrastructure.EF.Configurations;

public class ResolutionConfiguration : IEntityTypeConfiguration<ResolutionEntity>
{
	public void Configure(EntityTypeBuilder<ResolutionEntity> builder)
	{
		builder.HasKey(e => e.Id);
		builder.Property(e => e.Id).HasColumnName("ResolutionID");

		builder.Property(e => e.Actions).IsRequired().HasMaxLength(500);

		builder.Property(e => e.Status)
			.IsRequired()
			.HasMaxLength(50)
			.HasConversion<string>()
			.HasDefaultValue(ResolutionStatus.Pending);
	}
}

