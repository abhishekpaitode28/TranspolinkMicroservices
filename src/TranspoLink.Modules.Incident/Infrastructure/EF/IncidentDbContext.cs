using Microsoft.EntityFrameworkCore;
using System.Reflection.Emit;
using TranspoLink.Modules.Incident.Infrastructure.EF.Configurations;
using IncidentEntity = TranspoLink.Modules.Incident.Domain.Entities.Incident;
using ResolutionEntity = TranspoLink.Modules.Incident.Domain.Entities.Resolution;

namespace TranspoLink.Modules.Incident.Infrastructure.EF;

public class IncidentDbContext : DbContext
{
	public IncidentDbContext(DbContextOptions<IncidentDbContext> options) : base(options) { }

	public DbSet<IncidentEntity> Incidents { get; set; }
	public DbSet<ResolutionEntity> Resolutions { get; set; }

	protected override void OnModelCreating(ModelBuilder modelBuilder)
	{
		modelBuilder.ApplyConfiguration(new IncidentConfiguration());
		modelBuilder.ApplyConfiguration(new ResolutionConfiguration());
	}
}