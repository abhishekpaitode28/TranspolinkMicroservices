using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Transport.Domain.Entities;
using TranspoLink.Modules.Transport.Infrastructure.EF.Configurations;

namespace TranspoLink.Modules.Transport.Infrastructure.EF.Data
{
    public class TransportDbContext : DbContext
    {
        public TransportDbContext(DbContextOptions<TransportDbContext> options) : base(options)
        {
        }

        public DbSet<TransportRoute> TransportRoutes { get; set; }

        public DbSet<Schedule> Schedules { get; set; }

        public DbSet<Fleet> Fleets { get; set; }

        public DbSet<FleetAssignment> FleetAssignments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.ApplyConfiguration(new RouteConfiguration());

            modelBuilder.ApplyConfiguration(new ScheduleConfiguration());

            modelBuilder.ApplyConfiguration(new FleetConfiguration());

            modelBuilder.ApplyConfiguration(new FleetAssignmentConfiguration());
        }
    }

}