// ============================================================
// TranspoLink.Modules.Reporting — Program.cs (Microservice)
// Port : 5007
// ============================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;
using System.Text;
using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Reporting.Infrastructure.EF;

var builder = WebApplication.CreateBuilder(args);

// ── Module ────────────────────────────────────────────────────────────────────
// ReportingServicesExtension commented out — uncomment in Phase 6
// builder.Services.AddReportingModule(builder.Configuration);
builder.Services.AddDbContext<ReportingDbContext>(options =>
	options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

// ── Controllers ───────────────────────────────────────────────────────────────
builder.Services.AddControllers();

// ── JWT validation ─────────────────────────────────────────────────────────
var jwtKey = Encoding.UTF8.GetBytes(builder.Configuration["Jwt:Key"]!);
builder.Services
	.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
	.AddJwtBearer(options =>
	{
		options.TokenValidationParameters = new TokenValidationParameters
		{
			ValidateIssuer = true,
			ValidateAudience = true,
			ValidateLifetime = true,
			ValidateIssuerSigningKey = true,
			ValidIssuer = builder.Configuration["Jwt:Issuer"],
			ValidAudience = builder.Configuration["Jwt:Audience"],
			IssuerSigningKey = new SymmetricSecurityKey(jwtKey),
			ClockSkew = TimeSpan.Zero
		};
	});
builder.Services.AddAuthorization();

// ── Swagger with Bearer Authorize button ──────────────────────────────────────
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
	c.SwaggerDoc("v1", new OpenApiInfo
	{
		Title = "TranspoLink — Reporting Service",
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
		name: "reporting-db");

// Phase 6: uncomment AddReportingModule

// =============================================================================
var app = builder.Build();
// =============================================================================

// ── Exception handling middleware ─────────────────────────────────────────────
app.UseMiddleware<TranspoLink.Api.Middleware.ExceptionHandlingMiddleware>();



// ── Swagger UI ────────────────────────────────────────────────────────────────
app.UseSwagger();
app.UseSwaggerUI(c =>
{
	c.SwaggerEndpoint("/swagger/v1/swagger.json", "Reporting Service v1");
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



app.Run();