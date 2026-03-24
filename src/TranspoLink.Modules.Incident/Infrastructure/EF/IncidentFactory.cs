using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using TranspoLink.Modules.Incident.Infrastructure.EF;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Data
{
	public class ApplicationIdentityDbContextFactory : IDesignTimeDbContextFactory<IncidentDbContext>
	{
		public IncidentDbContext CreateDbContext(string[] args)
		{
			var config = new ConfigurationBuilder()
				.SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Transpolink.Api"))
				.AddJsonFile("appsettings.json")
				.Build();

			var optionsBuilder = new DbContextOptionsBuilder<IncidentDbContext>();

			optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

			return new IncidentDbContext(optionsBuilder.Options);

		}
	}
}

