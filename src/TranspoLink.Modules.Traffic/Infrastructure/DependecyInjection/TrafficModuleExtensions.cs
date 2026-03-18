//using System;
//using System.Collections.Generic;
//using System.Text;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using TranspoLink.Modules.Traffic.Infrastructure.Data;

//namespace TranspoLink.Modules.Traffic.Infrastructure.DependecyInjection
//{
//	public static class TrafficModuleExtensions
//	{
//		public static IServiceCollection AddTrafficModule(this IServiceCollection services,IConfiguration config)
//		{
//			services.AddDbContext<TrafficFlowMonitoringDbContext>(options =>
//			options.UseSqlServer(config.GetConnectionString("Default"))
//				);

//			return services;
			
//		}
//	}
//}
