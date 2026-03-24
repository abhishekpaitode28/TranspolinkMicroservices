using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace TranspoLink.Modules.Transport.Infrastructure.EF.Data
{
    public class TransportDbContextFactory : IDesignTimeDbContextFactory<TransportDbContext>
    {
        public TransportDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<TransportDbContext>();

            optionsBuilder.UseSqlServer("Server=LTIN718012\\SQLEXPRESS;Database=TranspoLink;Trusted_Connection=True;TrustServerCertificate=True;");

            return new TransportDbContext(optionsBuilder.Options);
        }
    }
}
