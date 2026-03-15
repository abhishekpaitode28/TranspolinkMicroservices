//using Microsoft.EntityFrameworkCore;

//using TranspoLink.Modules.Incident;

//namespace TranspoLink.Modules.Incident.Infrastructure.EF; // Dot notation is better

//public class TrafficDbContext : DbContext
//{
//    public TrafficDbContext(DbContextOptions<TrafficDbContext> options) : base(options) { }

//    public DbSet<Incident> Incidents { get; set; }
//    public DbSet<Resolution> Resolutions { get; set; }

//    protected override void OnModelCreating(ModelBuilder modelBuilder)
//    {
//        // Incident Configuration
//        modelBuilder.Entity<Incident>(entity =>
//        {
//            // 'Id' is inherited from BaseEntity
//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.Id).HasColumnName("IncidentID");

//            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
//            entity.Property(e => e.Status).HasDefaultValue("Pending");
//        });

//        // Resolution Configuration
//        modelBuilder.Entity<Resolution>(entity =>
//        {
//            entity.HasKey(e => e.Id);
//            entity.Property(e => e.Id).HasColumnName("ResolutionID");

//            // Local Foreign Key Relation (Within the same module)
//            entity.HasOne(r => r.Incident)
//                  .WithMany(i => i.Resolutions)
//                  .HasForeignKey(r => r.IncidentId);
//        });
//    }
//}
