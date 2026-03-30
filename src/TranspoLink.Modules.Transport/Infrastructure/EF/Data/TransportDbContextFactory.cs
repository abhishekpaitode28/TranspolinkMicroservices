using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Transport.Infrastructure.EF.Data;
namespace TranspoLink.Modules.Transport.Infrastructure.EF.Data
{
    public class TransportDbContextFactory : IDesignTimeDbContextFactory<TransportDbContext>
    {
        public TransportDbContext CreateDbContext(string[] args)
        {
            var config = new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../Transpolink.Api"))
                .AddJsonFile("appsettings.json")
                .Build();
            var optionsBuilder = new DbContextOptionsBuilder<TransportDbContext>();
            optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));
            return new TransportDbContext(optionsBuilder.Options);
        }
    }
}
