using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using TranspoLink.Api.Extensions;
using TranspoLink.Modules.Identity.Infrastructure.DependencyInjection;
using TranspoLink.Modules.Notification.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();
app.UseNotificationModule();

// Pipeline

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// custom exception & logging pipeline
app.UseApplicationPipeline(app.Environment);

app.MapControllers();

await app.SeedData();

app.Run();

