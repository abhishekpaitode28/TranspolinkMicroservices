using Microsoft.OpenApi.Models;
using TranspoLink.Modules.Compliance.Infrastructure.DependencyInjection;
using TranspoLink.Modules.Identity.Infrastructure.DependencyInjection;
using TranspoLink.Modules.Incident.Infrastructure.DependencyInjection;
using TranspoLink.Modules.Reporting.Infrastructure.DependencyInjection;
using TranspoLink.Modules.Traffic.Infrastructure.DependencyInjection;
using TranspoLink.Modules.Transport.Infrastructure.EF.DependencyInjection;

namespace TranspoLink.Api.Extensions
{
    public static class ServiceCollectionExtensions
    {
        public static IServiceCollection AddApplicationServices(
            this IServiceCollection services,
            IConfiguration config)
        {
            // 1. Core API Services
            services.AddControllers();
            services.AddEndpointsApiExplorer();

            // 2. Cross-Origin Resource Sharing
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", policy =>
                {
                    policy.AllowAnyOrigin()
                          .AllowAnyMethod()
                          .AllowAnyHeader();
                });
            });

            // 3. Swagger with JWT Security
            services.AddSwaggerGen(options =>
            {
                options.SwaggerDoc("v1", new OpenApiInfo
                {
                    Title = "TranspoLink API",
                    Version = "v1",
                    Description = "API for TranspoLink application"
                });

                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
                {
                    Name = "Authorization",
                    Type = SecuritySchemeType.Http,
                    Scheme = "Bearer",
                    BearerFormat = "JWT",
                    In = ParameterLocation.Header,
                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
                });

                options.AddSecurityRequirement(new OpenApiSecurityRequirement
                {
                    {
                        new OpenApiSecurityScheme
                        {
                            Reference = new OpenApiReference
                            {
                                Type = ReferenceType.SecurityScheme,
                                Id = "Bearer"
                            }
                        },
                        Array.Empty<string>()
                    }
                });
            });

            // 4. Register Modules
            services.AddReportingModule(config);
            services.AddComplianceModule(config);
            services.AddIdentityModule(config);
		    services.AddIncidentModule(config);
            services.AddTrafficModule(config);
            services.AddTransportModule(config);
            return services;
        }
    }
}