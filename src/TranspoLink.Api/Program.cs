using Microsoft.AspNetCore.Diagnostics;
using TranspoLink.Api.Extensions;


var builder = WebApplication.CreateBuilder(args);


builder.Services.AddApplicationServices(builder.Configuration);

var app = builder.Build();

app.UseApplicationPipeline(app.Environment);

app.MapControllers();



app.Run();