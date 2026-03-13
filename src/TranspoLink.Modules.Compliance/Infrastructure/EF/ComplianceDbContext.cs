using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Compliance.Entities;

namespace TranspoLink.Modules.Compliance.Infrastructure.EF
{
	// Add the <ComplianceDbContext> type here 
	public class ComplianceDbContext(DbContextOptions<ComplianceDbContext> options) : DbContext(options)
	{
		public DbSet<Audit> Audit { get; set; }
		public DbSet<ComplianceRecord> ComplianceRecord { get; set; }
	}
}