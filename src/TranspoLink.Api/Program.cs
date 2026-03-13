using Microsoft.EntityFrameworkCore;
<<<<<<< HEAD
using TranspoLink.Modules.Traffic.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TrafficFlowMonitoringDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("Default"),
		sql => sql.MigrationsAssembly("TranspoLink.Api")   // <- put your API assembly name here
	));

var app = builder.Build();

app.Run();
=======
using projectfinal.Controllers.data;

using TranspoLink.SharedKernel.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
builder.Services.AddDbContext<ComplianceDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
>>>>>>> eff40c3986c8b792a4ede521dc320ad22087ec48
