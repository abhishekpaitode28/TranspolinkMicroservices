using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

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
    }

}