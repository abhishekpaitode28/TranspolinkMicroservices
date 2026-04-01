using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data;
 
namespace TranspoLink.Modules.Compliance.Infrastructure.EF;
 
public class ComplianceDbContextFactory : IDesignTimeDbContextFactory<ComplianceDbContext>
{
	public ComplianceDbContext CreateDbContext(string[] args)
	{
        var config = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Transpolink.Api"))
                .AddJsonFile("appsettings.json")
                .Build();

        var optionsBuilder = new DbContextOptionsBuilder<ComplianceDbContext>();

        optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

        return new ComplianceDbContext(optionsBuilder.Options);
    }
}