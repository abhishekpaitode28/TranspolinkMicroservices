using FluentValidation;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Incident.Application.DTOs;
using TranspoLink.Modules.Incident.Application.Interfaces;
using TranspoLink.Modules.Incident.Application.Mappings;
using TranspoLink.Modules.Incident.Application.Services;
using TranspoLink.Modules.Incident.Application.Validators.Incident;
using TranspoLink.Modules.Incident.Application.Validators.Resolution;
using TranspoLink.Modules.Incident.Infrastructure.EF;
using TranspoLink.Modules.Incident.Infrastructure.EF.Repositories;
using TranspoLink.SharedKernel.Interfaces;
using TranspoLink.Modules.Incident.Infrastructure.Services;
using IncidentEntity = TranspoLink.Modules.Incident.Domain.Entities.Incident;
using ResolutionEntity = TranspoLink.Modules.Incident.Domain.Entities.Resolution;

namespace TranspoLink.Modules.Incident.Infrastructure.DependencyInjection;

public static class IncidentServiceExtension
{
	public static IServiceCollection AddIncidentModule(
		this IServiceCollection services,
		IConfiguration configuration)
	{
		// 1. DbContext
		services.AddDbContext<IncidentDbContext>(options =>
			options.UseSqlServer(configuration.GetConnectionString("Default")));

		// 2. Repositories
		services.AddScoped<IRepository<IncidentEntity>, IncidentRepository<IncidentEntity>>();
		services.AddScoped<IRepository<ResolutionEntity>, IncidentRepository<ResolutionEntity>>();

		// 3. Services
		services.AddScoped<IIncidentService, IncidentService>();
		services.AddScoped<IResolutionService, ResolutionService>();

		// 4. AutoMapper
		services.AddAutoMapper(cfg =>
		{
			cfg.AddProfile<IncidentMappingProfile>();
			cfg.AddProfile<ResolutionMappingProfile>();
		});

		// 5. FluentValidation
		services.AddScoped<IValidator<CreateIncidentDto>, CreateIncidentValidator>();
		services.AddScoped<IValidator<UpdateIncidentDto>, UpdateIncidentValidator>();
		services.AddScoped<IValidator<UpdateIncidentStatusDto>, UpdateIncidentStatusValidator>();
		services.AddScoped<IValidator<CreateResolutionDto>, CreateResolutionValidator>();
		services.AddScoped<IValidator<UpdateResolutionDto>, UpdateResolutionValidator>();
		services.AddScoped<IValidator<UpdateResolutionStatusDto>, UpdateResolutionStatusValidator>();

		// 6. CurrentUserService
		//    ICurrentUserService reads the JWT claims from HttpContext.
		//    In the monolith this was registered by the Identity module.
		//    Each microservice must register it independently.
		services.AddHttpContextAccessor();
		services.AddScoped<ICurrentUserService, CurrentUserService>();

		// NOTE: AddApplicationPart() removed.
		//       It was only needed when the API host loaded controllers
		//       from a foreign assembly. Controllers now run in the same host.

		return services;
	}
}