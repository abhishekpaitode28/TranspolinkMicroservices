using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Transport.Infrastructure.EF.Data
{
	public class TransportDbContextFactory : IDesignTimeDbContextFactory<TransportDbContext>
	{
		public TransportDbContext CreateDbContext(string[] args)
		{
			// Reads appsettings.json from the current module folder
			// No dependency on TranspoLink.Api
			var config = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false)
				.Build();

			var optionsBuilder = new DbContextOptionsBuilder<TransportDbContext>();
			optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

			return new TransportDbContext(optionsBuilder.Options);
		}
	}
}