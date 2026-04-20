// ============================================================
// TranspoLink.Modules.Identity — Program.cs (Microservice)
// Port : 5001
// ============================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using TranspoLink.Modules.Identity.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

// ── Module ────────────────────────────────────────────────────────────────────
builder.Services.AddIdentityModule(builder.Configuration);

// ── Controllers ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// JWT handled inside AddIdentityModule — no separate setup needed

// ── Swagger with Bearer Authorize button ──────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "TranspoLink — Identity Service",
		Version = "v1"
	});

	// Bearer token Authorize button
	c.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
	{
		Name = "Authorization",
		Type = SecuritySchemeType.Http,
		Scheme = "bearer",
		BearerFormat = "JWT",
		In = ParameterLocation.Header,
		Description = "Enter your JWT token (without Bearer prefix)"
	});

	c.AddSecurityRequirement(new OpenApiSecurityRequirement
	{
		{
			new OpenApiSecurityScheme
			{
				Reference = new OpenApiReference
				{
					Type = ReferenceType.SecurityScheme,
					Id   = "Bearer"
				}
			},
			Array.Empty<string>()
		}
	});
});

// ── CORS ──────────────────────────────────────────────────────────────────────
builder.Services.AddCors(options =>
	options.AddPolicy("AllowAll", p =>
		p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

// ── Health checks ─────────────────────────────────────────────────────────────
builder.Services.AddHealthChecks()
	.AddSqlServer(
		connectionString: builder.Configuration.GetConnectionString("Default")!,
		name: "identity-db");


// =============================================================================
var app = builder.Build();
// =============================================================================

// ── Exception handling middleware ─────────────────────────────────────────────
app.UseMiddleware<TranspoLink.Api.Middleware.ExceptionHandlingMiddleware>();



// ── Swagger UI ────────────────────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
	c.SwaggerEndpoint("/swagger/v1/swagger.json", "Identity Service v1");
	c.RoutePrefix = "swagger";
});

// ── Pipeline ──────────────────────────────────────────────────────────────────

app.UseCors("AllowAll");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

// ── Endpoints ─────────────────────────────────────────────────────────────────
app.MapControllers();
app.MapHealthChecks("/health");

await app.SeedData();

app.Run();