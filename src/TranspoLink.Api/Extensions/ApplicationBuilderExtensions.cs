using Microsoft.AspNetCore.Diagnostics;
using TranspoLink.Api.Middleware;


namespace TranspoLink.Api.Extensions;

public static class ApplicationBuilderExtensions
{


    public static IApplicationBuilder UseApplicationPipeline(


     this IApplicationBuilder app,


     IWebHostEnvironment env)


    {
        app.UseMiddleware<ExceptionHandlingMiddleware>();



        if (env.IsDevelopment())


        {
            app.UseSwagger();


            app.UseSwaggerUI();


            //app.UseDeveloperExceptionPage();


        }

        app.UseHttpsRedirection();

        app.UseCors("AllowAll");


        app.UseRouting();



        app.UseAuthentication();


        app.UseAuthorization();



        return app;


    }
      

}