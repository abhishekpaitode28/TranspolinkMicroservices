using System;
using System.Collections.Generic;

namespace TranspoLink.Modules.Reporting.Application.DTOs
{
    public class ReportDto
    {
        public Guid Id { get; set; }
        public string Scope { get; set; } = string.Empty;
        public string Metrics { get; set; } = string.Empty;
        public DateTime GeneratedDate { get; set; }
    }

    public class ReportQueryParams
    {
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? City { get; set; }
    }

    public class GenerateReportRequestDto
    {
        public string Scope { get; set; } = "General";
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public string? Format { get; set; }
    }

    public class GenerateReportResponseDto
    {
        public Guid ReportId { get; set; }
        public string Scope { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public DateTime GeneratedDate { get; set; }
        public string? DownloadUrl { get; set; }
    }

    public class ScheduleReportRequestDto
    {
        public string Scope { get; set; } = string.Empty;
        public string Frequency { get; set; } = "Daily";
        public string? RecipientUserID { get; set; }
        public string? Format { get; set; }
    }

    public class ScheduleReportResponseDto
    {
        public Guid ScheduleId { get; set; }
        public string Scope { get; set; } = string.Empty;
        public string Frequency { get; set; } = string.Empty;
        public DateTime NextRunAt { get; set; }
        public bool IsActive { get; set; }
    }

    // Insight DTOs used by Analytics and Dashboard
    public class TrafficInsightsDto { public double AvgSpeed { get; set; } public string PeakHours { get; set; } = ""; }
    public class IncidentInsightsDto { public int TotalAccidents { get; set; } public double AvgResolutionTime { get; set; } }
    public class TransportComplianceInsightsDto { public int ViolationCount { get; set; } }
    public class PerformanceAnalysisDto { public string MetricName { get; set; } = ""; public double Value { get; set; } }
    public class DashboardSummaryDto { public int TotalIncidents { get; set; } public int ActiveCongestion { get; set; } }
    public class TrafficVolumeTrendDto { public DateTime Date { get; set; } public int Volume { get; set; } }
    public class CongestionHeatmapDto { public string Location { get; set; } = ""; public int Intensity { get; set; } }
    public class IncidentBreakdownDto { public string Type { get; set; } = ""; public int Count { get; set; } }
    public class TransportPerformanceDto { public double OnTimeRate { get; set; } }
    public class ComplianceOverviewDto { public int TotalAudits { get; set; } public double ComplianceRate { get; set; } }
}