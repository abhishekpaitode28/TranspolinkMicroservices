using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Reporting.Infrastructure.EF;

public class ReportingDbContextFactory : IDesignTimeDbContextFactory<ReportingDbContext>
{
	public ReportingDbContext CreateDbContext(string[] args)
	{
		var config = new ConfigurationBuilder()
			.SetBasePath(Directory.GetCurrentDirectory())
			.AddJsonFile("appsettings.json", optional: false)
			.Build();

		var optionsBuilder = new DbContextOptionsBuilder<ReportingDbContext>();
		optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

		return new ReportingDbContext(optionsBuilder.Options);
	}
}