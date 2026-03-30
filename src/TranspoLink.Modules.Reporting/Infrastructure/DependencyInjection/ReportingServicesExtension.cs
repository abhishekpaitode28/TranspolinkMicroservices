//using FluentValidation;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using TranspoLink.Modules.Reporting.Application.DTOs;
//using TranspoLink.Modules.Reporting.Application.Interfaces;
//using TranspoLink.Modules.Reporting.Application.Mappings;
//using TranspoLink.Modules.Reporting.Application.Services;
//using TranspoLink.Modules.Reporting.Application.Validators;
//using TranspoLink.Modules.Reporting.Infrastructure.EF;
//using TranspoLink.Modules.Reporting.Infrastructure.EF.Repositories;
//using TranspoLink.SharedKernel.Interfaces.Reporting;

//namespace TranspoLink.Modules.Reporting.Infrastructure.DependencyInjection
//{
//    public static class ReportingServiceExtension
//    {
//        public static IServiceCollection AddReportingModule(this IServiceCollection services, IConfiguration config)
//        {
//            // 1. Database Registration
//            services.AddDbContext<ReportingDbContext>(options =>
//                options.UseSqlServer(config.GetConnectionString("Default")));

//            // 2. Repository & Service Registration
//            services.AddScoped<IReportRepository, ReportRepository>();
//            services.AddScoped<IReportingService, ReportingService>();

//            // 3. AutoMapper (Specific to Reporting)
//            services.AddAutoMapper(cfg => { }, typeof(ReportingMappingProfile).Assembly);

//			// 4. Validation (Specific to Reporting)
//			//services.AddFluentValidationAutoValidation();
//			//services.AddValidatorsFromAssembly(typeof(ReportValidator).Assembly);
//			services.AddScoped<IValidator<ReportDto>, ReportValidator>();

//			return services;
//        }
//    }
//}