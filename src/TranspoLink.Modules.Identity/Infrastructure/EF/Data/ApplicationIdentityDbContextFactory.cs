using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;

namespace TranspoLink.Modules.Identity.Infrastructure.EF.Data
{
    public class ApplicationIdentityDbContextFactory:IDesignTimeDbContextFactory<ApplicationIdentityDbContext>
    {
       public ApplicationIdentityDbContext CreateDbContext(string[] args)
        {
            var config= new ConfigurationBuilder()
                .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(),"../Transpolink.Api"))
                .AddJsonFile("appsettings.json")
                .Build();

            var optionsBuilder = new DbContextOptionsBuilder<ApplicationIdentityDbContext>();

            optionsBuilder.UseSqlServer(config.GetConnectionString("Default"));

            return new ApplicationIdentityDbContext(optionsBuilder.Options);

        }
    }
}

