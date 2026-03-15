
//using Microsoft.OpenApi;
//using Microsoft.OpenApi.Models;
//using TranspoLink.Modules.Identity.Infrastructure.DependencyInjection;

//namespace  TranspoLink.Api.Extensions
//{
//    public static class ServiceCollectionExtensions
//    {
//        public static IServiceCollection AddApplicationServices(
//            this IServiceCollection services,
//            IConfiguration config)
//        {
//            services.AddControllers();
//            services.AddEndpointsApiExplorer();

//            services.AddSwaggerGen(options =>
//            {
//                options.SwaggerDoc("v1", new Microsoft.OpenApi.OpenApiInfo
//                {
//                    Title = "TranspoLink API",
//                    Version = "v1",
//                    Description = "API for TranspoLink application"
//                });

//                options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
//                {
//                    Name = "Authorization",
//                    Type = SecuritySchemeType.Http,
//                    Scheme = "Bearer",
//                    BearerFormat = "JWT",
//                    In = ParameterLocation.Header,
//                    Description = "JWT Authorization header using the Bearer scheme. Example: \"Authorization: Bearer {token}\""
//                });

//                options.AddSecurityRequirement(new OpenApiSecurityRequirement
//            {
//                {
//                    new OpenApiSecurityScheme
//                    {
//                        Reference=new OpenApi
//                        {
//                            Type=ReferenceType.SecurityScheme,
//                            Id="Bearer"
//                        }
//                    },
//                    []
//                }
//            });



//            });

//            services.AddIdentityModule(config);

//            return services;
//        }
//    }
//}