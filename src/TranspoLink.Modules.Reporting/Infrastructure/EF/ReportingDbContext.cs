using System.Reflection.Emit;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Reporting.Domain.Entities;
using TranspoLink.Modules.Reporting.Infrastructure.EF.Configurations;

namespace TranspoLink.Modules.Reporting.Infrastructure.EF
{
    public class ReportingDbContext : DbContext
    {
        public ReportingDbContext(DbContextOptions<ReportingDbContext> options) : base(options) { }

        public DbSet<Report> Reports => Set<Report>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Report>().Property(r => r.Id).HasColumnName("ReportID"); //BaseEntity ID into ReportID
            // Apply the configuration from this assembly
            modelBuilder.ApplyConfiguration(new ReportConfiguration());
        }
    }
}
