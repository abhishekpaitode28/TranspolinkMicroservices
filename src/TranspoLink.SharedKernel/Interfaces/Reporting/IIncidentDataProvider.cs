using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TranspoLink.SharedKernel.Interfaces.Reporting;

public interface IIncidentDataProvider
{
    Task<IEnumerable<IncidentSummary>> GetIncidentSummariesAsync(DateTime from, DateTime to, string city);
    Task<IEnumerable<IncidentHotspotData>> GetIncidentHotspotsAsync(DateTime from, DateTime to, string city);
    Task<double> GetAvgResolutionTimeHoursAsync(DateTime from, DateTime to, string city);
}

public class IncidentSummary
{
    public string IncidentID { get; set; } = string.Empty;
    public string Type { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty;
}

public class IncidentHotspotData
{
    public string Location { get; set; } = string.Empty;
    public int Count { get; set; }
    public string Severity { get; set; } = string.Empty;
}