using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Compliance.Entities;

namespace TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data
{
	public class ComplianceDbContext(DbContextOptions<ComplianceDbContext> options) : DbContext(options)
	{
		public DbSet<Audit> Audits { get; set; }
		public DbSet<ComplianceRecord> ComplianceRecords { get; set; }

		protected override void OnModelCreating(ModelBuilder modelBuilder)
		{
			base.OnModelCreating(modelBuilder);

			// Mapping Audit.Id to AuditID in the database
			modelBuilder.Entity<Audit>()
				.Property(a => a.Id)
				.HasColumnName("AuditID");

			// Mapping ComplianceRecord.Id to ComplianceRecordID in the database
			modelBuilder.Entity<ComplianceRecord>()
				.Property(c => c.Id)
				.HasColumnName("ComplianceRecordID");
		}
	}
}
