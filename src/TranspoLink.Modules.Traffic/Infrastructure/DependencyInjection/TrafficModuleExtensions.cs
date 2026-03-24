using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TranspoLink.Modules.Traffic.Application.Interfaces;
using TranspoLink.Modules.Traffic.Application.Services;
using TranspoLink.Modules.Traffic.Infrastructure.Data;

namespace TranspoLink.Modules.Traffic.Infrastructure.DependencyInjection
{
	public static class TrafficModuleExtensions
	{
		public static IServiceCollection AddTrafficModule(this IServiceCollection services,IConfiguration config)
		{
			services.AddDbContext<TrafficFlowMonitoringDbContext>(options =>
			options.UseSqlServer(config.GetConnectionString("Default"))
			);

			services.AddAutoMapper(cfg => {

				cfg.AddMaps(typeof(TrafficModuleExtensions).Assembly);

			});

			services.AddScoped<ITrafficFlowRepository, TrafficFlowService>();
			services.AddScoped<IRoadSegmentRepository, RoadSegmentService>();

			return services;
			
		}
	}
}
