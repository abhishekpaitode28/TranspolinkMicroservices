//using TranspoLink.Modules.Reporting.Application.DTOs;
//using TranspoLink.Modules.Reporting.Application.Interfaces;
//using TranspoLink.Modules.Reporting.Domain.Entities;
//using TranspoLink.SharedKernel.Interfaces.Reporting;

//namespace TranspoLink.Modules.Reporting.Application.Services
//{
//    public class ReportingService : IReportingService
//    {
//        private readonly IReportRepository _repository;
//        private readonly ITrafficDataProvider _traffic;
//        private readonly IIncidentDataProvider _incident;
//        private readonly IComplianceDataProvider _compliance;
//        private readonly ITransportDataProvider _transport;
//        // 1. New Providers Added
//        private readonly IUserDataProvider _user;
//        private readonly INotificationDataProvider _notification;

//        public ReportingService(
//            IReportRepository repository,
//            ITrafficDataProvider traffic,
//            IIncidentDataProvider incident,
//            IComplianceDataProvider compliance,
//            ITransportDataProvider transport,
//            IUserDataProvider user,           // Added
//            INotificationDataProvider notification) // Added
//        {
//            _repository = repository;
//            _traffic = traffic;
//            _incident = incident;
//            _compliance = compliance;
//            _transport = transport;
//            _user = user;
//            _notification = notification;
//        }

//        // --- Report Management ---
//        public async Task<GenerateReportResponseDto> GenerateReportAsync(GenerateReportRequestDto request)
//        {
//            var report = new Report { Id = Guid.NewGuid(), Scope = request.Scope, GeneratedDate = DateTime.UtcNow };
//            await _repository.AddAsync(report);
//            await _repository.SaveChangesAsync();
//            return new GenerateReportResponseDto { ReportId = report.Id, Scope = report.Scope, Status = "Generated" };
//        }

//        public async Task<IEnumerable<GenerateReportResponseDto>> GetReportHistoryAsync()
//        {
//            var reports = await _repository.GetAllAsync();
//            return reports.Select(r => new GenerateReportResponseDto { ReportId = r.Id, Scope = r.Scope });
//        }

//        public async Task<GenerateReportResponseDto?> GetReportStatusAsync(Guid reportId)
//        {
//            var report = await _repository.GetByIdAsync(reportId);
//            return report == null ? null : new GenerateReportResponseDto { ReportId = report.Id, Status = "Completed" };
//        }

//        // --- Analytics ---
//        public async Task<TrafficInsightsDto> GetTrafficTrendsAsync(string city, int days)
//        {
//            return new TrafficInsightsDto { AvgSpeed = 55.0, PeakHours = $"Last {days} days in {city}" };
//        }

//        public async Task<PerformanceAnalysisDto> GetHotspotAnalysisAsync(string city)
//        {
//            return new PerformanceAnalysisDto { MetricName = $"Hotspots for {city}", Value = 5 };
//        }

//        // --- Dashboard (Updated with Identity and Notification KPIs) ---
//        public async Task<DashboardDto> GetCityDashboardAsync(string city)
//        {
//            var now = DateTime.UtcNow;
//            var start = now.AddDays(-1);

//            // Fetching all data in parallel or sequence
//            var congestion = await _traffic.GetCongestionIndexAsync(city);
//            var complianceRate = await _compliance.GetComplianceRatePercentAsync(start, now, city);
//            var incidents = await _incident.GetIncidentSummariesAsync(start, now, city);
//            var transportPerf = await _transport.GetOnTimePerformancePercentAsync(start, now, city);

//            // 2. Integration of User & Notification Data
//            var activeUsers = await _user.GetActiveUserCountAsync();
//            var alertsCount = await _notification.GetTotalAlertsSentTodayAsync(city);
//            var topOfficer = await _user.GetUserNameAsync(Guid.NewGuid()); // Random GUID for mock

//            return new DashboardDto
//            {
//                City = city,
//                LastUpdated = now,
//                CityMobilityStatus = congestion > 70 ? "Critical" : (congestion > 40 ? "Congested" : "Stable"),

//                // Traffic & Incident
//                CongestionIndex = congestion,
//                TotalActiveIncidents = incidents.Count(),
//                ActiveIncidentsCount = incidents.Count(),

//                // Transport & Compliance
//                OnTimePerformance = transportPerf,
//                SystemPunctualityRate = transportPerf,
//                ComplianceRate = complianceRate,

//                // Identity & Notifications (THE NEW KPIs)
//                ActiveOfficersOnField = activeUsers,
//                TopPerformingOfficer = topOfficer,
//                AlertsSentToday = alertsCount
//            };
//        }

//        // --- Placeholders ---
//        public async Task<DashboardSummaryDto> GetDashboardSummaryAsync(ReportQueryParams q) => new();
//        public async Task<IEnumerable<TrafficVolumeTrendDto>> GetTrafficVolumeTrendsAsync(ReportQueryParams q) => new List<TrafficVolumeTrendDto>();
//        public async Task<IEnumerable<CongestionHeatmapDto>> GetCongestionHeatmapAsync(ReportQueryParams q) => new List<CongestionHeatmapDto>();
//        public async Task<IEnumerable<IncidentBreakdownDto>> GetIncidentBreakdownAsync(ReportQueryParams q) => new List<IncidentBreakdownDto>();
//        public async Task<TransportPerformanceDto> GetTransportPerformanceAsync(ReportQueryParams q) => new();
//        public async Task<ComplianceOverviewDto> GetComplianceOverviewAsync(ReportQueryParams q) => new();
//        public async Task<ScheduleReportResponseDto> ScheduleReportAsync(ScheduleReportRequestDto request) => new() { ScheduleId = Guid.NewGuid() };
//    }
//}