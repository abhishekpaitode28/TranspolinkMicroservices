using System.Reflection;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Compliance.Entities;

namespace TranspoLink.Modules.Compliance.Infrastructure.EF
{
	public class ComplianceDbContext(DbContextOptions options) : DbContext(options)
	{
		public DbSet<Audit> Audit { get; set; }
		public DbSet<ComplianceRecord> ComplianceRecord {  get; set; }
	}
}