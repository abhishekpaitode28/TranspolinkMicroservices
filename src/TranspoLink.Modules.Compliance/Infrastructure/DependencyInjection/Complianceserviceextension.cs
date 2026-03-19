using System;
using System.Collections.Generic;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using TranspoLink.Modules.Compliance.Application.Services;
using TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data;
using TranspoLink.Modules.Compliance.Infrastructure.Repositories;

namespace TranspoLink.Modules.Compliance.Infrastructure.DependencyInjection
{
	public static class Complianceserviceextension
	{
		public static IServiceCollection AddComplianceModule(this IServiceCollection services,IConfiguration Complianceconfig)
		{
			services.AddDbContextFactory<ComplianceDbContext>(options =>
			options.UseSqlServer(Complianceconfig.GetConnectionString("Default")));


			
		    services.AddScoped<IComplianceRepository, ComplianceRepository>();
			services.AddScoped<IComplianceRecordRepository, ComplianceRecordRepository>();

			// 2. Services (Application Layer)
			services.AddScoped<IComplianceService, ComplianceService>();
			services.AddScoped<IComplianceRecordService, ComplianceRecordService>();


			return services;

		}
	}
}
