using TranspoLink.Modules.Notification.Infrastructure.EF;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace TranspoLink.Modules.Notification.Infrastructure.EF.Data
{
	public class NotificationFactory : IDesignTimeDbContextFactory<NotificationDbContext>
	{
		public NotificationDbContext CreateDbContext(string[] args)
		{
			// Reads appsettings.json from the current module folder
			// No dependency on TranspoLink.Api
			var config = new ConfigurationBuilder()
				.SetBasePath(Directory.GetCurrentDirectory())
				.AddJsonFile("appsettings.json", optional: false)
				.Build();

			var optionsBuilder = new DbContextOptionsBuilder<NotificationDbContext>();
			optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

			return new NotificationDbContext(optionsBuilder.Options);
		}
	}
}