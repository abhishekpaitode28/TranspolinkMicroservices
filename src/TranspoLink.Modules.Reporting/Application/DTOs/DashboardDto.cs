namespace TranspoLink.Modules.Reporting.Application.DTOs;

public class DashboardDto
{
    // Basic Info
    public string City { get; set; } = string.Empty;
    public DateTime LastUpdated { get; set; } = DateTime.Now;
    public string CityMobilityStatus { get; set; } = "Stable"; // Stable, Congested, Critical

    // Traffic Data
    public int CongestionIndex { get; set; } // Current real-time index

    // Incident Data
    public int TotalActiveIncidents { get; set; }
    public int ActiveIncidentsCount { get; set; } // Compatibility field

    // Transport Data
    public double OnTimePerformance { get; set; } // Percentage
    public double SystemPunctualityRate { get; set; } // Compatibility field

    // Compliance Data
    public double ComplianceRate { get; set; } // Overall audit score

    // Identity Data (New - From IUserDataProvider)
    public int ActiveOfficersOnField { get; set; }
    public string TopPerformingOfficer { get; set; } = string.Empty;

    // Notification Data (From Notification Module)
    public int AlertsSentToday { get; set; }



}