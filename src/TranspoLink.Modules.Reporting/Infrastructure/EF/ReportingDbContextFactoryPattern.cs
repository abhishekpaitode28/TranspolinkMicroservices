using Microsoft.EntityFrameworkCore;

using Microsoft.EntityFrameworkCore.Design;

namespace TranspoLink.Modules.Reporting.Infrastructure.EF;

public class ComplianceDbContextFactory : IDesignTimeDbContextFactory<ReportingDbContext>
{
    public ReportingDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ReportingDbContext>();

        // Use the same connection string name as your appsettings.json

        // For local development, you can hardcode it here just for the migration tool

        optionsBuilder.UseSqlServer("Server=LTIN718754\\SQLEXPRESS2;Database=TranspoLink;Trusted_Connection=True;TrustServerCertificate=True;");

        return new ReportingDbContext(optionsBuilder.Options);

    }

}
