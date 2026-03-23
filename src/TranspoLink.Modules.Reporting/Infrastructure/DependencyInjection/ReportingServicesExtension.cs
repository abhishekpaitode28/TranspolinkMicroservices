using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TranspoLink.Modules.Reporting.Application.Interfaces;
using TranspoLink.Modules.Reporting.Application.Services;
using TranspoLink.Modules.Reporting.Infrastructure.EF;
using TranspoLink.Modules.Reporting.Infrastructure.EF.Repositories;
using TranspoLink.SharedKernel.Interfaces.Reporting;

namespace TranspoLink.Modules.Reporting.Infrastructure.DependencyInjection
{
    public static class ReportingServiceExtension
    {
        public static IServiceCollection AddReportingModule(this IServiceCollection services, IConfiguration config)
        {
            // 1. Database Registration
            services.AddDbContext<ReportingDbContext>(options =>
                options.UseSqlServer(config.GetConnectionString("Default")));

            // 2. Repository Registration (Important: Fixed CS0246/CS0311)
            services.AddScoped<IReportRepository, ReportRepository>();

            // 3. Service Registration (Unified Reporting Service)
            services.AddScoped<IReportingService, ReportingService>();

            // 4. Register Mock Providers for Cross-Module Data
            RegisterMockDataProviders(services);

            return services;
        }

        private static void RegisterMockDataProviders(IServiceCollection services)
        {
            services.AddScoped<IUserDataProvider, MockUserProvider>();  
            services.AddScoped<ITrafficDataProvider, MockTrafficProvider>();
            services.AddScoped<IIncidentDataProvider, MockIncidentProvider>();
            services.AddScoped<IComplianceDataProvider, MockComplianceProvider>();
            services.AddScoped<ITransportDataProvider, MockTransportProvider>();
            services.AddScoped<INotificationDataProvider, MockNotificationProvider>();
        }
    }

    // --- Mock Providers Implementation ---

    public class MockUserProvider : IUserDataProvider
    {
        public Task<string> GetUserNameAsync(Guid userId) => Task.FromResult("Agalya - Admin");

        public Task<int> GetActiveUserCountAsync() => Task.FromResult(150); // 150 users online-la irukura maari

        public Task<UserRoleSummary> GetUserRoleSummaryAsync()
        {
            return Task.FromResult(new UserRoleSummary
            {
                TotalAdmins = 5,
                TotalOfficers = 45,
                TotalCitizens = 1200,
                TotalOperators = 25
            });
        }
    }

    public class MockNotificationProvider : INotificationDataProvider
    {
        public Task<int> GetNotificationCountByCategoryAsync(string category, DateTime from, DateTime to)
            => Task.FromResult(new Random().Next(10, 100));

        public Task<int> GetTotalAlertsSentTodayAsync(string city)
            => Task.FromResult(45); // Fake count for dashboard

        public Task<IEnumerable<NotificationSummary>> GetRecentAlertsAsync(string city, int count)
        {
            var alerts = new List<NotificationSummary>
            {
                new() { Message = "Accident reported at Anna Salai", Category = "Incident", CreatedDate = DateTime.Now.AddMinutes(-30), Status = "Sent" },
                new() { Message = "Bus Route 10A Delayed by 15 mins", Category = "Transport", CreatedDate = DateTime.Now.AddMinutes(-15), Status = "Sent" }
            };
            return Task.FromResult((IEnumerable<NotificationSummary>)alerts);
        }
    }
    public class MockTrafficProvider : ITrafficDataProvider
    {
        public Task<int> GetCongestionIndexAsync(string c) => Task.FromResult(42);
        public Task<IEnumerable<TrafficFlowData>> GetTrafficFlowAsync(DateTime f, DateTime t, string c) => Task.FromResult(Enumerable.Empty<TrafficFlowData>());
        public Task<IEnumerable<RoadCongestionData>> GetRoadCongestionAsync(DateTime f, DateTime t, string c) => Task.FromResult(Enumerable.Empty<RoadCongestionData>());
    }

    public class MockIncidentProvider : IIncidentDataProvider
    {
        public Task<IEnumerable<IncidentSummary>> GetIncidentSummariesAsync(DateTime f, DateTime t, string c) => Task.FromResult(Enumerable.Empty<IncidentSummary>());
        public Task<IEnumerable<IncidentHotspotData>> GetIncidentHotspotsAsync(DateTime f, DateTime t, string c) => Task.FromResult(Enumerable.Empty<IncidentHotspotData>());
        public Task<double> GetAvgResolutionTimeHoursAsync(DateTime f, DateTime t, string c) => Task.FromResult(2.5);
    }

    public class MockComplianceProvider : IComplianceDataProvider
    {
        public Task<ComplianceSummary> GetComplianceSummaryAsync(DateTime f, DateTime t, string c) => Task.FromResult(new ComplianceSummary { TotalAudits = 10, Passed = 8, Failed = 2 });
        public Task<double> GetComplianceRatePercentAsync(DateTime f, DateTime t, string c) => Task.FromResult(85.0);
    }

    public class MockTransportProvider : ITransportDataProvider
    {
        public Task<IEnumerable<RouteDelayData>> GetRouteDelaysAsync(DateTime f, DateTime t, string c) => Task.FromResult(Enumerable.Empty<RouteDelayData>());
        public Task<double> GetOnTimePerformancePercentAsync(DateTime f, DateTime t, string c) => Task.FromResult(92.0);
    }
}