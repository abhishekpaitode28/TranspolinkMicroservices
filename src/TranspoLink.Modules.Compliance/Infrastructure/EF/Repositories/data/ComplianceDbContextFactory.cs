using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data;

namespace TranspoLink.Modules.Compliance.Infrastructure.EF;

public class ComplianceDbContextFactory : IDesignTimeDbContextFactory<ComplianceDbContext>
{
	public ComplianceDbContext CreateDbContext(string[] args)
	{
		var optionsBuilder = new DbContextOptionsBuilder<ComplianceDbContext>();

		// Use the same connection string name as your appsettings.json
		// For local development, you can hardcode it here just for the migration tool
		optionsBuilder.UseSqlServer("Server=LTIN717939\\SQLEXPRESS;Database=TranspoLink;Trusted_Connection=True;TrustServerCertificate=True;");

		return new ComplianceDbContext(optionsBuilder.Options);
	}
}