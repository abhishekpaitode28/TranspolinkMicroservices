using Microsoft.AspNetCore.Diagnostics;
using TranspoLink.Api.Extensions;


var builder = WebApplication.CreateBuilder(args);

// register each module's services



var app = builder.Build();

app.UseApplicationPipeline(app.Environment);

app.MapControllers();



app.Run();