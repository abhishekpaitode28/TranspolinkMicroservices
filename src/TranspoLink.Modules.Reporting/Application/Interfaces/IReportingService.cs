using TranspoLink.Modules.Reporting.Application.DTOs;

namespace TranspoLink.Modules.Reporting.Application.Interfaces
{
    public interface IReportingService
    {
        // --- Report Management ---
        Task<GenerateReportResponseDto> GenerateReportAsync(GenerateReportRequestDto request);
        Task<ScheduleReportResponseDto> ScheduleReportAsync(ScheduleReportRequestDto request);
        Task<IEnumerable<GenerateReportResponseDto>> GetReportHistoryAsync();
        Task<GenerateReportResponseDto?> GetReportStatusAsync(Guid reportId);

        // --- Analytics (Merged from IAnalyticsService) ---
        Task<TrafficInsightsDto> GetTrafficTrendsAsync(string city, int days);
        Task<PerformanceAnalysisDto> GetHotspotAnalysisAsync(string city);

        // --- Dashboard (Merged from DashboardService) ---
        Task<DashboardDto> GetCityDashboardAsync(string city);

        // --- Detailed Dashboard Analytics ---
        Task<DashboardSummaryDto> GetDashboardSummaryAsync(ReportQueryParams query);
        Task<IEnumerable<TrafficVolumeTrendDto>> GetTrafficVolumeTrendsAsync(ReportQueryParams query);
        Task<IEnumerable<CongestionHeatmapDto>> GetCongestionHeatmapAsync(ReportQueryParams query);
        Task<IEnumerable<IncidentBreakdownDto>> GetIncidentBreakdownAsync(ReportQueryParams query);
        Task<TransportPerformanceDto> GetTransportPerformanceAsync(ReportQueryParams query);
        Task<ComplianceOverviewDto> GetComplianceOverviewAsync(ReportQueryParams query);



    }
}