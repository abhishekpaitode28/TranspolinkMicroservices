using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Traffic.Infrastructure.Data
{
	public class TrafficDbContextFactory : IDesignTimeDbContextFactory<TrafficFlowMonitoringDbContext>
	{
		public TrafficFlowMonitoringDbContext CreateDbContext(string[] args) 
		{
			var config = new ConfigurationBuilder()
				.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../TranspoLink.Api"))
				.AddJsonFile("appsettings.json")
				.Build();
			var optionsBuilder = new DbContextOptionsBuilder<TrafficFlowMonitoringDbContext>();
			optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));
			return new TrafficFlowMonitoringDbContext(optionsBuilder.Options);

		}
	}
}