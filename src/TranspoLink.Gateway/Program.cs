// ============================================================
// TranspoLink.Gateway — Program.cs
// Port: 5000
// JWT is validated HERE — services trust gateway requests
// ============================================================

using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Ocelot.DependencyInjection;
using Ocelot.Middleware;
using Swashbuckle.AspNetCore.SwaggerUI;
using System.Text;

var builder = WebApplication.CreateBuilder(args);

builder.Configuration
	.AddJsonFile("ocelot.json", optional: false, reloadOnChange: true);

// ── JWT validation at gateway level ───────────────────────────────────────────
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

builder.Services.AddHttpClient();
builder.Services.AddOcelot(builder.Configuration);

builder.Services.AddCors(options =>
	options.AddPolicy("AllowAll", p =>
		p.AllowAnyOrigin().AllowAnyMethod().AllowAnyHeader()));

var app = builder.Build();

app.UseCors("AllowAll");
app.UseAuthentication();
app.UseAuthorization();

app.UseSwaggerUI(c =>
{
	c.SwaggerEndpoint("/swagger-identity/v1/swagger.json", "Identity Service");
	c.SwaggerEndpoint("/swagger-incident/v1/swagger.json", "Incident Service");
	c.SwaggerEndpoint("/swagger-traffic/v1/swagger.json", "Traffic Service");
	c.SwaggerEndpoint("/swagger-transport/v1/swagger.json", "Transport Service");
	c.SwaggerEndpoint("/swagger-notification/v1/swagger.json", "Notification Service");
	c.SwaggerEndpoint("/swagger-compliance/v1/swagger.json", "Compliance Service");
	c.SwaggerEndpoint("/swagger-reporting/v1/swagger.json", "Reporting Service");
	c.RoutePrefix = "swagger";
});

await app.UseOcelot();

app.Run();