using Microsoft.EntityFrameworkCore;
<<<<<<< HEAD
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

=======
using TranspoLink.Modules.Traffic.Infrastructure.EF;
using TranspoLink.SharedKernel.Interfaces;

var builder = WebApplication.CreateBuilder(args);

>>>>>>> Road_&_Traffic_Flow_Monitoring
// Add services to the container.

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
<<<<<<< HEAD
builder.Services.AddDbContext<ComplianceDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
=======
builder.Services.AddDbContext<TrafficDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
>>>>>>> Road_&_Traffic_Flow_Monitoring

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
	app.MapOpenApi();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

<<<<<<< HEAD
app.Run();
>>>>>>> eff40c3986c8b792a4ede521dc320ad22087ec48
=======
app.Run();
>>>>>>> Road_&_Traffic_Flow_Monitoring
