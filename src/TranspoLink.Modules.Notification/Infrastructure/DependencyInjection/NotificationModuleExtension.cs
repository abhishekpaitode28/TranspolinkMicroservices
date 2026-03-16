//using Microsoft.AspNetCore.SignalR;
//using Microsoft.EntityFrameworkCore;
//using Microsoft.Extensions.Configuration;
//using Microsoft.Extensions.DependencyInjection;
//using TranspoLink.Modules.Notification.Application.Interfaces;
//using TranspoLink.Modules.Notification.Application.Services;
//using TranspoLink.Modules.Notification.Infrastructure.EF;
//using TranspoLink.Modules.Notification.Infrastructure.Hubs;

//namespace TranspoLink.Modules.Notification.Infrastructure.DependencyInjection
//{
//    public static class NotificationModuleExtension
//    {
//        public static IServiceCollection AddNotificationModule(this IServiceCollection services, IConfiguration configuration)
//        {
//            services.AddDbContext<NotificationDbContext>(options =>
//                options.UseSqlServer(configuration.GetConnectionString("DefaultConnection")));

//            services.AddScoped<INotificationService, NotificationService>();

//            // SignalR for real-time push (optional)
//            services.AddSignalR();

//            return services;
//        }
//    }
//}