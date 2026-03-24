using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TranspoLink.SharedKernel.Interfaces.Reporting;

public interface ITransportDataProvider
{
    Task<IEnumerable<RouteDelayData>> GetRouteDelaysAsync(DateTime from, DateTime to, string city);
    Task<double> GetOnTimePerformancePercentAsync(DateTime from, DateTime to, string city);
}

public class RouteDelayData
{
    public string RouteID { get; set; } = string.Empty;
    public string RouteName { get; set; } = string.Empty;
    public double AvgDelayMinutes { get; set; }
}