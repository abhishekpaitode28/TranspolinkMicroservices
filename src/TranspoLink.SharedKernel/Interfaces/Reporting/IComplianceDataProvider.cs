using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace TranspoLink.SharedKernel.Interfaces.Reporting;

public interface IComplianceDataProvider
{
    Task<ComplianceSummary> GetComplianceSummaryAsync(DateTime from, DateTime to, string city);
    Task<double> GetComplianceRatePercentAsync(DateTime from, DateTime to, string city);
}

public class ComplianceSummary
{
    public int TotalAudits { get; set; }
    public int Passed { get; set; }
    public int Failed { get; set; }
}