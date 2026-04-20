using TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Compliance.Infrastructure.EF
{
	public class ComplianceDbContextFactory : IDesignTimeDbContextFactory<ComplianceDbContext>
	{
		public ComplianceDbContext CreateDbContext(string[] args)
		{
			// Reads appsettings.json from the current module folder
			// No dependency on TranspoLink.Api
			var config = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false)
				.Build();

			var optionsBuilder = new DbContextOptionsBuilder<ComplianceDbContext>();
			optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

			return new ComplianceDbContext(optionsBuilder.Options);
		}
	}
}