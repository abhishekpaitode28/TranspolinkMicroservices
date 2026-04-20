using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TranspoLink.Modules.Compliance.Application.Interfaces;
using TranspoLink.Modules.Compliance.Application.Services;
using TranspoLink.Modules.Compliance.Infrastructure.EF.Repositories.data;
using TranspoLink.Modules.Compliance.Infrastructure.HttpClients;
using TranspoLink.Modules.Compliance.Infrastructure.Repositories;

namespace TranspoLink.Modules.Compliance.Infrastructure.DependencyInjection
{
	public static class Complianceserviceextension
	{
		public static IServiceCollection AddComplianceModule(
			this IServiceCollection services,
			IConfiguration Complianceconfig)
		{
			// ── 1. Database ───────────────────────────────────────────────────
			services.AddDbContextFactory<ComplianceDbContext>(options =>
				options.UseSqlServer(Complianceconfig.GetConnectionString("Default")));

			// ── 2. Repositories ───────────────────────────────────────────────
			services.AddScoped<IComplianceRepository, ComplianceRepository>();
			services.AddScoped<IComplianceRecordRepository, ComplianceRecordRepository>();

			// ── 3. Services ───────────────────────────────────────────────────
			services.AddScoped<IComplianceService, ComplianceService>();
			services.AddScoped<IComplianceRecordService, ComplianceRecordService>();

			// ── 4. HTTP Context ───────────────────────────────────────────────
			services.AddHttpContextAccessor();

			// ── 5. HTTP Client — Identity service ─────────────────────────────
			services.AddHttpClient<IIdentityServiceClient, IdentityServiceClient>(
				client =>
				{
					client.BaseAddress = new Uri("http://localhost:5001/");
					client.Timeout = TimeSpan.FromSeconds(10);
				});

			// ── 6. HTTP Client — Incident service ─────────────────────────────
			services.AddHttpClient<IIncidentServiceClient, IncidentServiceClient>(
				client =>
				{
					client.BaseAddress = new Uri("http://localhost:5002/");
					client.Timeout = TimeSpan.FromSeconds(10);
				});

			// ── 7. HTTP Client — Transport service ────────────────────────────
			services.AddHttpClient<ITransportServiceClient, TransportServiceClient>(
				client =>
				{
					client.BaseAddress = new Uri("http://localhost:5004/");
					client.Timeout = TimeSpan.FromSeconds(10);
				});

			return services;
		}
	}
}