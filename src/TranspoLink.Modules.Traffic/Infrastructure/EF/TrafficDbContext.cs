using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Traffic.Domain.Entities;
using TranspoLink.Modules.Traffic.Entities;



namespace TranspoLink.Modules.Traffic.Infrastructure.EF
{
	public class TrafficDbContext(DbContextOptions options) : DbContext(options)
	{
		public DbSet<RoadSegment> RoadSegments { get; set; }
		public DbSet<TrafficFlow> TrafficFlows { get; set; }
	}
}