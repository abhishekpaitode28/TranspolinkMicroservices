using Microsoft.OpenApi.Models;
using Microsoft.EntityFrameworkCore;
using FluentValidation;
using AutoMapper;
using FluentValidation.AspNetCore;
using TranspoLink.Modules.Reporting.Infrastructure.EF;
using TranspoLink.Modules.Reporting.Application.Interfaces;
using TranspoLink.Modules.Reporting.Application.Services;
using TranspoLink.Modules.Reporting.Application.Mappings;
using TranspoLink.Modules.Reporting.Application.Validators;
using TranspoLink.Modules.Reporting.Infrastructure.EF.Repositories;
using TranspoLink.SharedKernel.Interfaces.Reporting;

namespace TranspoLink.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration config)
        {
            services.AddControllers();
            services.AddEndpointsApiExplorer();

            // 1. Swagger
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo { Title = "TranspoLink API", Version = "v1" });
            });

            // 2. DB
            services.AddDbContext<ReportingDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("Default")));

            // 3. AutoMapper
            services.AddAutoMapper(cfg => { }, typeof(ReportingMappingProfile).Assembly);

            // 4. Validation
            services.AddFluentValidationAutoValidation();
            services.AddValidatorsFromAssembly(typeof(ReportValidator).Assembly);

            // 5. Unified Module Registration
            services.AddScoped<IReportRepository, ReportRepository>();
            services.AddScoped<IReportingService, ReportingService>();

            return services;
        }
    }
}