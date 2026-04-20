using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Incident.Infrastructure.EF;

public class IncidentDbContextFactory : IDesignTimeDbContextFactory<IncidentDbContext>
{
	public IncidentDbContext CreateDbContext(string[] args)
	{
		var config = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json", optional: false)
			.Build();

		var optionsBuilder = new DbContextOptionsBuilder<IncidentDbContext>();
		optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

		return new IncidentDbContext(optionsBuilder.Options);
	}
}