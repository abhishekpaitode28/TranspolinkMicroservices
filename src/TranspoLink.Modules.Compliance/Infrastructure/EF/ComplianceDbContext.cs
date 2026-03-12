using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Compliance.Entities;

namespace projectfinal.Controllers.data
{
	//hello world hari
	public class ComplianceDbContext(DbContextOptions options) : DbContext(options)
	{
		public DbSet<Audit> Audit { get; set; }
		public DbSet<ComplianceRecord> ComplianceRecord {  get; set; }
	}
}