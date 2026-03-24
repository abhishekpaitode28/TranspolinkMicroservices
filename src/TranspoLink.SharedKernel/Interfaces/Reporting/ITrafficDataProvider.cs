using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TranspoLink.SharedKernel.Interfaces.Reporting;

public interface ITrafficDataProvider
{
    Task<IEnumerable<TrafficFlowData>> GetTrafficFlowAsync(DateTime from, DateTime to, string city);
    Task<IEnumerable<RoadCongestionData>> GetRoadCongestionAsync(DateTime from, DateTime to, string city);
    Task<int> GetCongestionIndexAsync(string city);
}

public class TrafficFlowData
{
    public DateTime Date { get; set; }
    public int VehicleCount { get; set; }
    public double AvgSpeedKmh { get; set; }
}

public class RoadCongestionData
{
    public string RoadName { get; set; } = string.Empty;
    public double CongestionPercent { get; set; }
}