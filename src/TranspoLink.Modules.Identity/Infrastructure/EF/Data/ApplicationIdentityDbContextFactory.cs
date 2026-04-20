using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Data
{
	public class ApplicationIdentityDbContextFactory : IDesignTimeDbContextFactory<ApplicationIdentityDbContext>
	{
		public ApplicationIdentityDbContext CreateDbContext(string[] args)
		{
			var config = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json")
				.Build();

			var optionsBuilder = new DbContextOptionsBuilder<ApplicationIdentityDbContext>();
			optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

			return new ApplicationIdentityDbContext(optionsBuilder.Options);
		}
	}
}