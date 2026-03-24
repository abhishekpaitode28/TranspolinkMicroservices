using Microsoft.AspNetCore.Diagnostics;
using TranspoLink.Api.Extensions;
using TranspoLink.Modules.Identity.Infrastructure.DependencyInjection;
using TranspoLink.Modules.Incident.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);

builder.Services.AddIncidentModule(builder.Configuration);

var app = builder.Build();

app.UseApplicationPipeline(app.Environment);

app.MapControllers();

await app.SeedData();

app.Run();
