//using Microsoft.AspNetCore.Diagnostics;


//namespace TranspoLink.Api.Extensions;

//public static class ApplicationBuilderExtensions
//{
//    public static IApplicationBuilder UseApplicationPipeline(
//        this IApplicationBuilder app,
//        IWebHostEnvironment env)
//    {
//        // 1. Exception handler — always first so it catches everything below
//        app.UseMiddleware<ExceptionHandlerMiddleware>();

//        // 2. Request/response logging
//        app.UseMiddleware<RequestLoggingMiddl>();

//        // 3. Swagger — development only
//        if (env.IsDevelopment())
//        {
//            app.UseSwagger();
//            app.UseSwaggerUI();
//        }

//        // 4. HTTPS redirect
//        app.UseHttpsRedirection();

//        // 5. Auth — Authentication before Authorization, always
//        app.UseAuthentication();
//        app.UseAuthorization();

//        return app;
//    }
//}