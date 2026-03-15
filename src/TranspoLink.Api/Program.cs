using TranspoLink.Modules.Identity.Infrastructure.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddIdentityModule(builder.Configuration);

builder.Services.AddEndpointsApiExplorer();

builder.Services.AddSwaggerGen();

var app = builder.Build();


if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

await app.SeedData();

app.Run();







//using TranspoLink.Api.Extensions;
//using TranspoLink.Modules.Identity.Infrastructure.DependencyInjection;

//var builder = WebApplication.CreateBuilder(args);

//builder.Services.AddApplicationServices(builder.Configuration);

//var app = builder.Build();

//app.UseApplicationPipeline(app.Environment);

//app.MapControllers();

//await app.SeedData();

//app.Run();


