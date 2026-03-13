<<<<<<< HEAD



=======
using Microsoft.EntityFrameworkCore;
using projectfinal.Controllers.data;
>>>>>>> 9a1c66dbd7abdd7585da7ff732aaff8228eb0654

using TranspoLink.SharedKernel.Interfaces;

var builder = WebApplication.CreateBuilder(args);

<<<<<<< HEAD

using TranspoLink.Modules.Traffic.Infrastructure.EF;
using TranspoLink.SharedKernel.Interfaces;

var builder = WebApplication.CreateBuilder(args);


=======
// Add services to the container.
>>>>>>> 9a1c66dbd7abdd7585da7ff732aaff8228eb0654

builder.Services.AddControllers();
// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();
<<<<<<< HEAD

builder.Services.AddDbContext<ComplianceDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

builder.Services.AddDbContext<TrafficDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));

=======
builder.Services.AddDbContext<ComplianceDbContext>(options => options.UseSqlServer(builder.Configuration.GetConnectionString("Default")));
>>>>>>> 9a1c66dbd7abdd7585da7ff732aaff8228eb0654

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

app.Run();

=======
app.Run();
>>>>>>> 9a1c66dbd7abdd7585da7ff732aaff8228eb0654
