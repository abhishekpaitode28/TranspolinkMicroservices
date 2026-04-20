using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Text;
using TranspoLink.Modules.Identity.Application.Interfaces;
using TranspoLink.Modules.Identity.Application.Services;
using TranspoLink.Modules.Identity.Domain.Entities;
using TranspoLink.Modules.Identity.Infrastructure.EF.Data;
using TranspoLink.Modules.Identity.Infrastructure.Services;
using TranspoLink.SharedKernel.Constants;
using TranspoLink.SharedKernel.Interfaces;

namespace TranspoLink.Modules.Identity.Infrastructure.DependencyInjection
{
	public static class IdentityServiceExtensions
	{
		public static IServiceCollection AddIdentityModule(
			this IServiceCollection services,
			IConfiguration configuration)
		{
			// ── 1. Database ───────────────────────────────────────────────────
			services.AddDbContext<ApplicationIdentityDbContext>(options =>
				options.UseSqlServer(configuration.GetConnectionString("Default")));

			// ── 2. JWT Authentication FIRST ───────────────────────────────────
			var key = Encoding.UTF8.GetBytes(configuration["Jwt:Key"]!);

			services.AddAuthentication(options =>
			{
				options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
				options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
			})
			.AddJwtBearer(options =>
			{
				options.TokenValidationParameters = new TokenValidationParameters
				{
					ValidateIssuer = true,
					ValidateAudience = true,
					ValidateLifetime = true,
					ValidateIssuerSigningKey = true,
					ValidIssuer = configuration["Jwt:Issuer"],
					ValidAudience = configuration["Jwt:Audience"],
					IssuerSigningKey = new SymmetricSecurityKey(key),
					ClockSkew = TimeSpan.Zero
				};
			});

			// ── 3. Identity Core AFTER JWT ────────────────────────────────────
			// AddIdentityCore does NOT override authentication schemes
			// AddIdentity DOES override — that's why we use Core here
			services.AddIdentityCore<ApplicationUser>(opts =>
			{
				opts.Password.RequireDigit = true;
				opts.Password.RequiredLength = 8;
				opts.Password.RequireNonAlphanumeric = false;
				opts.Password.RequireUppercase = true;
				opts.Password.RequireLowercase = true;
				opts.Lockout.MaxFailedAccessAttempts = 5;
				opts.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
				opts.Lockout.AllowedForNewUsers = true;
				opts.User.RequireUniqueEmail = true;
			})
			.AddRoles<IdentityRole<Guid>>()
			.AddEntityFrameworkStores<ApplicationIdentityDbContext>()
			.AddDefaultTokenProviders()
			.AddSignInManager<SignInManager<ApplicationUser>>();

			// ── 4. Authorization policies ─────────────────────────────────────
			services.AddAuthorizationBuilder()
				.AddPolicy(AppConstants.PolicyAdmin,
					p => p.RequireRole("Admin"))
				.AddPolicy(AppConstants.PolicyOfficerOrAbove,
					p => p.RequireRole("TrafficOfficer", "TransportOperator", "Admin", "Compliance"))
				.AddPolicy(AppConstants.PolicyCompliance,
					p => p.RequireRole("Compliance", "Admin"))
				.AddPolicy(AppConstants.PolicyOperator,
					p => p.RequireRole("TransportOperator", "Admin"));

			// ── 5. Services ───────────────────────────────────────────────────
			services.AddHttpContextAccessor();
			services.AddScoped<IAuthService, AuthService>();
			services.AddScoped<IUserService, UserService>();
			services.AddScoped<IAuditService, AuditLogService>();
			services.AddScoped<IJwtTokenService, JwtTokenService>();
			services.AddScoped<ICurrentUserService, CurrentUserService>();
			services.AddScoped<CurrentUserService>();

			return services;
		}
	}
}