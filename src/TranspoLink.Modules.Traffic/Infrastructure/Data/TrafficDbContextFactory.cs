using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Traffic.Infrastructure.Data
{
	public class TrafficDbContextFactory : IDesignTimeDbContextFactory<TrafficFlowMonitoringDbContext>
	{
		public TrafficFlowMonitoringDbContext CreateDbContext(string[] args)
		{
			// Reads appsettings.json from the current module folder
			// No dependency on TranspoLink.Api
			var config = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false)
				.Build();

			var optionsBuilder = new DbContextOptionsBuilder<TrafficFlowMonitoringDbContext>();
			optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

			return new TrafficFlowMonitoringDbContext(optionsBuilder.Options);
		}
	}
}