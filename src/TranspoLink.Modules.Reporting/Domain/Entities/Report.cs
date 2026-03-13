using TranspoLink.SharedKernel.Entities;

namespace TranspoLink.Modules.Reporting.Domain.Entities
{
    public class Report : BaseEntity
    {
        // Scope defines the area: "Traffic", "Incident", "Transport", or "Compliance"
        public string Scope { get; set; } = string.Empty;

        // Metrics stores aggregated data in JSON format (e.g., {"AverageSpeed": 45, "TotalAccidents": 12})
        public string Metrics { get; set; } = string.Empty;

        public DateTime GeneratedDate { get; set; } = DateTime.UtcNow;
    }
}
