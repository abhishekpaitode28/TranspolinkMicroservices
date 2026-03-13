public class TrafficDbContext : DbContext
{
    public TrafficDbContext(DbContextOptions<TrafficDbContext> options) : base(options) { }

    public DbSet<Incident> Incidents { get; set; }
    public DbSet<Resolution> Resolutions { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Incident Configuration
        modelBuilder.Entity<Incident>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("IncidentID"); // Renaming GUID to IncidentID
            
            entity.Property(e => e.Type).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).HasDefaultValue("Pending");
        });

        // Resolution Configuration
        modelBuilder.Entity<Resolution>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Id).HasColumnName("ResolutionID"); // Renaming GUID to ResolutionID

            // Local Foreign Key Relation
            entity.HasOne(r => r.Incident)
                  .WithMany(i => i.Resolutions)
                  .HasForeignKey(r => r.IncidentId);
        });
    }
}
