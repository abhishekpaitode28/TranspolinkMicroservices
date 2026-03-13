using Microsoft.EntityFrameworkCore;
using TranspoLink.Modules.Traffic.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<TrafficFlowMonitoringDbContext>(options =>
	options.UseSqlServer(
		builder.Configuration.GetConnectionString("Default"),
		sql => sql.MigrationsAssembly("TranspoLink.Api")   // <- put your API assembly name here
	));

var app = builder.Build();

app.Run();