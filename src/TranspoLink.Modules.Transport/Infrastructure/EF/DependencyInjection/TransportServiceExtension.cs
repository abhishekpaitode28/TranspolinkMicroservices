using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TranspoLink.Modules.Transport.Application.Interfaces;
using TranspoLink.Modules.Transport.Application.Services;
using TranspoLink.Modules.Transport.Infrastructure.EF.Data;
using AutoMapper;


namespace TranspoLink.Modules.Transport.Infrastructure.EF.DependencyInjection
{
    public static class TransportServiceExtensions
    {
       public static IServiceCollection AddTransportModule(
       this IServiceCollection services,IConfiguration config
       )
       {
            services.AddDbContext<TransportDbContext>(options =>
            options.UseSqlServer(config.GetConnectionString("Default")));


            services.AddAutoMapper(cfg => {
               
                cfg.AddMaps(typeof(TransportServiceExtensions).Assembly);
            });
            services.AddScoped<ITransportRepository, TransportRepositoryService>();
            services.AddScoped<IScheduleRepository, ScheduleRepositoryService>();
            services.AddScoped<IFleetRepository, FleetRepositoryService>();
            services.AddScoped<IFleetAssignmentRepository, FleetAssignmentRepositoryService>();




            return services;
       }
    }

   
}
